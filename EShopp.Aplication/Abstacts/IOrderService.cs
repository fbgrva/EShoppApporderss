using EShopp.Domain.Entities;

namespace EShopp.Aplication.Abstacts;

public interface IOrderService
{
    Task AddOrder(Order order);
    Task CreateOrderAsync(List<int> productIds);

    Task<IEnumerable<Order>> GetAllOrdersAsync();
    Task<Order> GetOrderByIdAsync(int id);

    Task RemoveOrder(int id);
}
