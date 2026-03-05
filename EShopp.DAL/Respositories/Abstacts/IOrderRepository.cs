using EShopp.Domain.Entities;

namespace EShopp.DAL.Respositories.Abstacts;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IEnumerable<Order>> GetAllWithProductsAsync();
}
