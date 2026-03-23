namespace AiOps.Api.Services;

public interface IOrderService
{
    int GetPendingCount();
    decimal GetDailyRevenue(DateTime date);
}
