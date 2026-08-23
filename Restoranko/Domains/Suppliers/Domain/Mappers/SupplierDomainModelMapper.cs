using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.DomainModelDtos;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Domain.Mappers;

public static class SupplierDomainModelMapper
{
    public static SupplierModelDto ToSupplierModelDto(
        this Supplier supplier, int productsCount, int representativesCount, PrimaryRepresentativeModelDto? primaryRepresentative) =>
        new(
            supplier.Id,
            supplier.CompanyName,
            supplier.Category,
            supplier.IsAllDay,
            supplier.OrderCutoffTime,
            supplier.PriceReminderSchedule,
            productsCount,
            representativesCount,
            primaryRepresentative);

    public static SalesRepresentativeModelDto ToSalesRepresentativeModelDto(this SalesRepresentative salesRepresentative) =>
        new(
            salesRepresentative.Id,
            salesRepresentative.SupplierId,
            salesRepresentative.FullName,
            salesRepresentative.PhoneNumber,
            salesRepresentative.Email,
            salesRepresentative.PreferredChannel);

    public static List<RestaurantRepresentativeModelDto> ToRestaurantRepresentativeModelDtos(
        this IEnumerable<Restaurant> restaurants,
        IEnumerable<RestaurantSupplierRepresentativeAssignment> assignments,
        IEnumerable<SalesRepresentative> salesRepresentatives)
    {
        var salesRepresentativesById = salesRepresentatives.ToDictionary(salesRepresentative => salesRepresentative.Id);
        var assignmentsByRestaurantId = assignments.ToDictionary(assignment => assignment.RestaurantId);

        return restaurants.Select(restaurant =>
        {
            if (assignmentsByRestaurantId.TryGetValue(restaurant.Id, out var assignment) &&
                salesRepresentativesById.TryGetValue(assignment.SalesRepresentativeId, out var salesRepresentative))
            {
                return new RestaurantRepresentativeModelDto(restaurant.Id, restaurant.Name, salesRepresentative.Id, salesRepresentative.FullName);
            }

            return new RestaurantRepresentativeModelDto(restaurant.Id, restaurant.Name, null, null);
        }).ToList();
    }
}
