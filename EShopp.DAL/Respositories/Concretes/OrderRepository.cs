using EShopp.DAL.Context;
using EShopp.DAL.Respositories.Abstacts;
using EShopp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EShopp.DAL.Respositories.Concretes;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    private readonly EShoppDbContext _context;

    public OrderRepository(EShoppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Order>> GetAllWithProductsAsync()
    {
        return await _context.Orders
            .Include(o => o.Products)
            .OrderByDescending(o => o.Id)
            .ToListAsync();
    }
}
