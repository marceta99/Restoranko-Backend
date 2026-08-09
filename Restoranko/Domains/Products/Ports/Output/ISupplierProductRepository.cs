using System.Linq.Expressions;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Infrastructure.Persistence;

namespace Restoranko.Domains.Products.Ports.Output;

public interface ISupplierProductRepository : IRepository<SupplierProduct>
{
    Task<IList<SupplierProduct>> GetSupplierProducts(Expression<Func<SupplierProduct, bool>> predicate);
}
