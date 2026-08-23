using Restoranko.Domains.Managers.Domain.Models;
using Restoranko.Domains.Messaging.Ports.Input;
using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Domains.Ordering.Domain.Mappers;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Ordering.Ports.Input;
using Restoranko.Domains.Ordering.Ports.Output;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.SupplierProducts.Domain.Models;
using Restoranko.Domains.SupplierProducts.Ports.Output;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.User.Domain;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Ordering.Domain.Services;

public sealed class OrderService(
    IRepository<RestaurantUser> restaurantUserRepository,
    IRepository<Restaurant> restaurantRepository,
    IRepository<RestaurantManagerAssignment> assignmentRepository,
    IRepository<RestaurantSupplierRepresentativeAssignment> representativeAssignmentRepository,
    IRepository<SalesRepresentative> salesRepresentativeRepository,
    ISupplierProductRepository supplierProductRepository,
    IOrderRepository orderRepository,
    IMessagingService messagingService) : IOrderService
{
    private const int ChainOrderHistoryPageSize = 15;

    public async Task<Result<IReadOnlyList<OrderableOfferModelDto>>> SearchOffers(Guid userId, Guid restaurantId, string? productName)
    {
        var restaurantAccess = await EnsureRestaurantAccess(userId, restaurantId);
        if (!restaurantAccess.IsSuccess)
        {
            return restaurantAccess.Error;
        }

        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return OrderErrors.RestaurantUserNotFound;
        }

        var chainId = restaurantUser.ChainId;
        var categoryFilter = ToCategoryFilter(restaurantUser);

        var supplierProducts = categoryFilter is null
            ? await GetAllOrderableSupplierProducts(chainId)
            : await GetOrderableSupplierProductsForCategory(chainId, categoryFilter.Value);

        if (!string.IsNullOrWhiteSpace(productName))
        {
            supplierProducts = supplierProducts
                .Where(supplierProduct => supplierProduct.Product.Name.Contains(productName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var assignedSupplierIds = (await representativeAssignmentRepository.GetAllWhere(assignment => assignment.RestaurantId == restaurantId))
            .Select(assignment => assignment.SupplierId)
            .ToHashSet();

        supplierProducts = supplierProducts
            .Where(supplierProduct => assignedSupplierIds.Contains(supplierProduct.SupplierId))
            .ToList();

        var currentTime = TimeOnly.FromDateTime(BelgradeTime.Now);

        return supplierProducts.ToOrderableOfferModelDtos(currentTime);
    }

    public async Task<Result<CartModelDto>> GetOrderCart(Guid userId, Guid restaurantId)
    {
        var restaurantAccess = await EnsureRestaurantAccess(userId, restaurantId);
        if (!restaurantAccess.IsSuccess)
        {
            return restaurantAccess.Error;
        }

        var order = await orderRepository.GetDraftOrderForUser(userId, restaurantId);

        return order is null
            ? CartModelDto.Empty(restaurantId)
            : order.ToCartModelDto();
    }

    public async Task<Result<CartModelDto>> AddItemToOrderCart(Guid userId, Guid restaurantId, CartOrderItemModelDto cartItem)
    {
        var restaurantAccess = await EnsureRestaurantAccess(userId, restaurantId);
        if (!restaurantAccess.IsSuccess)
        {
            return restaurantAccess.Error;
        }

        var supplierProduct = (await supplierProductRepository
                .GetSupplierProducts(supplierProduct => supplierProduct.SupplierId == cartItem.SupplierId && supplierProduct.ProductId == cartItem.ProductId))
                .FirstOrDefault();
        if (supplierProduct is null || supplierProduct.CurrentPrice is null)
        {
            return OrderErrors.SupplierProductNotOrderable;
        }

        var currentTime = TimeOnly.FromDateTime(BelgradeTime.Now);
        if (!supplierProduct.Supplier.IsAcceptingOrdersAt(currentTime))
        {
            return OrderErrors.SupplierNotAcceptingOrders;
        }

        var representativeAssignment = await representativeAssignmentRepository.GetFirstWhere(assignment =>
            assignment.SupplierId == cartItem.SupplierId && assignment.RestaurantId == restaurantId);
        if (representativeAssignment is null)
        {
            return OrderErrors.NoRepresentativeAssigned;
        }

        var salesRepresentative = await salesRepresentativeRepository.GetById(representativeAssignment.SalesRepresentativeId);
        if (salesRepresentative is null)
        {
            return OrderErrors.NoRepresentativeAssigned;
        }

        var order = await orderRepository.GetDraftOrderForUser(userId, restaurantId);
        if (order is null)
        {
            order = new Order(restaurantId, userId);
            await orderRepository.Add(order);
        }

        order.AddItem(
            supplierProduct.Supplier,
            salesRepresentative.Id,
            salesRepresentative.PreferredChannel,
            supplierProduct.Id,
            cartItem.Quantity,
            supplierProduct.CurrentPrice.Value,
            supplierProduct.Product.Name,
            supplierProduct.Product.UnitOfMeasure,
            supplierProduct.Product.PictureUrl);

        await orderRepository.SaveChanges();

        return order.ToCartModelDto();
    }

    public async Task<Result<CartModelDto>> UpdateOrderCartItemQuantity(Guid userId, Guid restaurantId, Guid cartItemId, decimal quantity)
    {
        var restaurantAccess = await EnsureRestaurantAccess(userId, restaurantId);
        if (!restaurantAccess.IsSuccess)
        {
            return restaurantAccess.Error;
        }

        var order = await orderRepository.GetDraftOrderForUser(userId, restaurantId);
        if (order is null)
        {
            return OrderErrors.CartItemNotFound;
        }

        var updatedItem = order.UpdateItemQuantity(cartItemId, quantity);
        if (!updatedItem.IsSuccess)
        {
            return updatedItem.Error;
        }

        await orderRepository.SaveChanges();

        return order.ToCartModelDto();
    }

    public async Task<Result<CartModelDto>> RemoveOrderCartItem(Guid userId, Guid restaurantId, Guid cartItemId)
    {
        var restaurantAccess = await EnsureRestaurantAccess(userId, restaurantId);
        if (!restaurantAccess.IsSuccess)
        {
            return restaurantAccess.Error;
        }

        var order = await orderRepository.GetDraftOrderForUser(userId, restaurantId);
        if (order is null)
        {
            return OrderErrors.CartItemNotFound;
        }

        var removedItem = order.RemoveItem(cartItemId);
        if (!removedItem.IsSuccess)
        {
            return removedItem.Error;
        }

        await orderRepository.SaveChanges();

        return order.ToCartModelDto();
    }

    public async Task<Result<CartModelDto>> SetNoteToSupplier(Guid userId, Guid restaurantId, Guid supplierId, string? note)
    {
        var restaurantAccess = await EnsureRestaurantAccess(userId, restaurantId);
        if (!restaurantAccess.IsSuccess)
        {
            return restaurantAccess.Error;
        }

        var order = await orderRepository.GetDraftOrderForUser(userId, restaurantId);
        if (order is null)
        {
            return OrderErrors.CartSupplierGroupNotFound;
        }

        var noteSet = order.SetNoteToSupplier(supplierId, note);
        if (!noteSet.IsSuccess)
        {
            return noteSet.Error;
        }

        await orderRepository.SaveChanges();

        return order.ToCartModelDto();
    }

    public async Task<Result<PlacedOrderModelDto>> PlaceOrder(Guid userId, Guid restaurantId)
    {
        var restaurantAccess = await EnsureRestaurantAccess(userId, restaurantId);
        if (!restaurantAccess.IsSuccess)
        {
            return restaurantAccess.Error;
        }

        var order = await orderRepository.GetDraftOrderForUser(userId, restaurantId);
        if (order is null)
        {
            return OrderErrors.CartIsEmpty;
        }

        var currentTime = TimeOnly.FromDateTime(BelgradeTime.Now);
        var placed = order.Place(currentTime);
        if (!placed.IsSuccess)
        {
            return placed.Error;
        }

        await orderRepository.SaveChanges();

        var restaurant = await restaurantRepository.GetById(restaurantId);

        if (restaurant == null)
        {
            return OrderErrors.RestaurantNotFound;
        }

        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return OrderErrors.RestaurantUserNotFound;
        }

        var creatorPhoneNumber = restaurantUser switch
        {
            RestaurantManager manager => manager.PhoneNumber,
            RestaurantChainAdmin chainAdmin => chainAdmin.PhoneNumber,
            _ => throw new InvalidOperationException(
                $"RestaurantUser {restaurantUser.Id} is neither a RestaurantManager nor a RestaurantChainAdmin."),
        };

        await messagingService.SendOrderMessages(restaurant, creatorPhoneNumber, order.SupplierOrders);

        return order.ToPlacedOrderModelDto();
    }

    public async Task<Result<IReadOnlyList<PlacedOrderModelDto>>> GetOrderHistory(Guid userId, Guid restaurantId, OrderHistoryFilterModelDto filter)
    {
        var restaurantAccess = await EnsureRestaurantAccess(userId, restaurantId);
        if (!restaurantAccess.IsSuccess)
        {
            return restaurantAccess.Error;
        }

        var orders = await orderRepository.GetOrderHistory(restaurantId, filter.FromDate, filter.ToDate, filter.SupplierId, filter.Status);

        var placedOrders = orders.Select(order => order.ToPlacedOrderModelDto());

        if (filter.MinPrice is not null)
        {
            placedOrders = placedOrders.Where(placedOrder => placedOrder.Total >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice is not null)
        {
            placedOrders = placedOrders.Where(placedOrder => placedOrder.Total <= filter.MaxPrice.Value);
        }

        return placedOrders.ToList();
    }

    public async Task<Result<ChainOrderHistoryModelDto>> GetChainOrderHistory(Guid userId, ChainOrderHistoryFilterModelDto filter)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return OrderErrors.RestaurantUserNotFound;
        }

        var visibleRestaurantIds = restaurantUser is RestaurantManager
            ? (await assignmentRepository.GetAllWhere(assignment => assignment.ManagerId == restaurantUser.Id))
                .Select(assignment => assignment.RestaurantId)
                .ToList()
            : (await restaurantRepository.GetAllWhere(restaurant => restaurant.ChainId == restaurantUser.ChainId))
                .Select(restaurant => restaurant.Id)
                .ToList();

        if (filter.RestaurantId is not null)
        {
            if (!visibleRestaurantIds.Contains(filter.RestaurantId.Value))
            {
                return OrderErrors.RestaurantAccessDenied;
            }

            visibleRestaurantIds = [filter.RestaurantId.Value];
        }

        var orders = await orderRepository.GetChainOrderHistory(visibleRestaurantIds, filter.FromDate, filter.ToDate);

        IEnumerable<OrderHistoryItemModelDto> orderHistory = orders.ToOrderHistoryItemModelDtos();

        if (filter.SupplierId is not null)
        {
            orderHistory = orderHistory.Where(line => line.SupplierId == filter.SupplierId.Value);
        }

        if (filter.Status is not null)
        {
            orderHistory = orderHistory.Where(line => line.DeliveryStatus == filter.Status.Value);
        }

        var orderHistoryItems = orderHistory.ToList();

        var totalSpend = orderHistoryItems.Sum(line => line.Total);
        var deliveredCount = orderHistoryItems.Count(line => line.DeliveryStatus == DeliveryStatus.RestaurantReceivedOrder);
        var inTransitCount = orderHistoryItems.Count(line => line.DeliveryStatus == DeliveryStatus.OrderMessageSentToSupplier);
        var needsAttentionCount = orderHistoryItems.Count(line =>
            line.DeliveryStatus == DeliveryStatus.RestaurantPartiallyReceivedOrder
            || line.DeliveryStatus == DeliveryStatus.OrderMessageSentToSupplierFailed
            || line.DeliveryStatus == DeliveryStatus.RestaurantDidNotReceiveOrder);

        var page = filter.Page < 1 ? 1 : filter.Page;
        var pagedLines = orderHistoryItems.Skip((page - 1) * ChainOrderHistoryPageSize).Take(ChainOrderHistoryPageSize).ToList();
        var hasMore = orderHistoryItems.Count > page * ChainOrderHistoryPageSize;

        return new ChainOrderHistoryModelDto(pagedLines, totalSpend, deliveredCount, inTransitCount, needsAttentionCount, hasMore);
    }

    public async Task<Result<PlacedOrderModelDto>> MarkSupplierOrderDeliveryStatus(
        Guid userId, Guid restaurantId, Guid orderId, Guid supplierId, DeliveryOutcome outcome, string? deliveryNote)
    {
        var restaurantAccess = await EnsureRestaurantAccess(userId, restaurantId);
        if (!restaurantAccess.IsSuccess)
        {
            return restaurantAccess.Error;
        }

        var order = await orderRepository.GetPlacedOrderForRestaurant(orderId, restaurantId);
        if (order is null)
        {
            return OrderErrors.OrderNotFound;
        }

        var marked = order.MarkSupplierOrderDeliveryStatus(supplierId, outcome, deliveryNote);
        if (!marked.IsSuccess)
        {
            return marked.Error;
        }

        await orderRepository.SaveChanges();

        return order.ToPlacedOrderModelDto();
    }

    private async Task<Result> EnsureRestaurantAccess(Guid userId, Guid restaurantId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return OrderErrors.RestaurantUserNotFound;
        }

        var restaurant = await restaurantRepository.GetById(restaurantId);
        if (restaurant is null || restaurant.ChainId != restaurantUser.ChainId)
        {
            return OrderErrors.RestaurantNotFound;
        }

        if (restaurantUser is RestaurantManager)
        {
            var isAssigned = await assignmentRepository.Any(assignment =>
                assignment.ManagerId == restaurantUser.Id && assignment.RestaurantId == restaurantId);
            if (!isAssigned)
            {
                return OrderErrors.RestaurantAccessDenied;
            }
        }

        return Result.Success();
    }

    private Task<IList<SupplierProduct>> GetAllOrderableSupplierProducts(Guid chainId) =>
        supplierProductRepository.GetSupplierProducts(supplierProduct =>
            supplierProduct.Product.ChainId == chainId
            && supplierProduct.CurrentPrice != null);

    private Task<IList<SupplierProduct>> GetOrderableSupplierProductsForCategory(Guid chainId, ProductCategory category) =>
        supplierProductRepository.GetSupplierProducts(supplierProduct =>
            supplierProduct.Product.ChainId == chainId
            && supplierProduct.CurrentPrice != null
            && supplierProduct.Product.Category == category);

    private static ProductCategory? ToCategoryFilter(RestaurantUser restaurantUser) =>
        restaurantUser switch
        {
            RestaurantManager { ManagerType: ManagerType.Food } => ProductCategory.Food,
            RestaurantManager { ManagerType: ManagerType.Drink } => ProductCategory.Drink,
            _ => null,
        };
}
