using AiOps.Api.Repositories;

namespace AiOps.Api.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public int GetPendingCount()
    {
        return _repository.GetPending().Count();
    }

    public decimal GetDailyRevenue(DateTime date)
    {
        return _repository.GetDailyRevenue(date);
    }
}
