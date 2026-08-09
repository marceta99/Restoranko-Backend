using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Products.Ports.Output;
using Restoranko.Infrastructure.Persistence;

namespace Restoranko.Domains.Products.Adapters.Output;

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
