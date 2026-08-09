using System.Linq.Expressions;
using Restoranko.Domains.SupplierProducts.Domain.Models;
using Restoranko.Infrastructure.Persistence;

namespace Restoranko.Domains.SupplierProducts.Ports.Output;

public interface ISupplierProductRepository : IRepository<SupplierProduct>
{
    Task<IList<SupplierProduct>> GetSupplierProducts(Expression<Func<SupplierProduct, bool>> predicate);
}
