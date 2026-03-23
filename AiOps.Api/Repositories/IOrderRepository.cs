using AiOps.Api.Entities;

namespace AiOps.Api.Repositories;

public interface IOrderRepository
{
    IEnumerable<Order> GetPending();
    decimal GetDailyRevenue(DateTime date);
}
