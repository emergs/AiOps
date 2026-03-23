using AiOps.Api.Data;
using AiOps.Api.Entities;

namespace AiOps.Api.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Order> GetPending()
    {
        return _context.Orders.Where(o => o.IsPending).ToList();
    }

    public decimal GetDailyRevenue(DateTime date)
    {
        return _context.Orders
            .Where(o => o.CreatedAt.Date == date.Date)
            .Sum(o => o.Total);
    }
}
