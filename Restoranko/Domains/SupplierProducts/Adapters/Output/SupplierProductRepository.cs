using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Restoranko.Domains.SupplierProducts.Domain.Models;
using Restoranko.Domains.SupplierProducts.Ports.Output;
using Restoranko.Infrastructure.Persistence;

namespace Restoranko.Domains.SupplierProducts.Adapters.Output;

public sealed class SupplierProductRepository(RestorankoDbContext dbContext)
    : Repository<SupplierProduct>(dbContext), ISupplierProductRepository
{
    public async Task<IList<SupplierProduct>> GetSupplierProducts(Expression<Func<SupplierProduct, bool>> predicate) =>
        await DbSet
            .Include(supplierProduct => supplierProduct.Supplier)
            .Include(supplierProduct => supplierProduct.Product)
            .Where(predicate)
            .ToListAsync();
}
