using EShopp.Aplication.Abstacts;
using EShopp.DAL.UnitOfWork;
using EShopp.Domain.Entities;
using System.Linq;

namespace EShopp.Aplication.Concretes;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task AddOrder(Order order)
    {
        if (order == null) throw new ArgumentNullException(nameof(order));

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CreateOrderAsync(List<int> productIds)
    {
        if (productIds == null || productIds.Count == 0)
            throw new Exception("Mehsul secilmeyib");

        var uniqueIds = productIds.Distinct().ToList();

        if (_unitOfWork.Products == null)
            throw new Exception("Products repository UnitOfWork-da null-dur (UnitOfWork constructor-u yoxla).");

        var allProducts = await _unitOfWork.Products.GetAllAsync() ?? Enumerable.Empty<Product>();
        var selectedProducts = allProducts.Where(p => uniqueIds.Contains(p.Id)).ToList();

        if (selectedProducts.Count != uniqueIds.Count)
            throw new Exception("Secilen mehsullardan biri tapilmadi");

        foreach (var p in selectedProducts)
        {
            if (p == null)
                throw new Exception("Product null geldi (repository-ni yoxla).");

            if (p.Quantity < 1)
                throw new Exception($"{p.Name} stokda yoxdur");
        }

        var order = new Order
        {
            OrderDate = DateTime.Now,
            Products = selectedProducts,
            TotalPrice = selectedProducts.Sum(p => p.Price)
        };

        foreach (var p in selectedProducts)
        {
            p.Quantity -= 1;
            _unitOfWork.Products.Update(p);
        }

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        return await _unitOfWork.Orders.GetAllWithProductsAsync()
               ?? Enumerable.Empty<Order>();
    }

    public async Task<Order> GetOrderByIdAsync(int id)
    {
        return await _unitOfWork.Orders.GetByIdAsync(id);
    }

    public async Task RemoveOrder(int id)
    {
        _unitOfWork.Orders.Delete(id);
        await _unitOfWork.SaveChangesAsync();
    }
}
