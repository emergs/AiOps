using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Net.Http.Json;

namespace AiOps.McpServer.Tools;

[McpServerToolType]
public class OrderTools
{
    private readonly HttpClient _http;

    public OrderTools(HttpClient http)
    {
        _http = http;
    }

    [McpServerTool(Name = "get_pending_orders_count"), Description("Retorna a quantidade de pedidos pendentes.")]
    public async Task<int> GetPendingOrdersCount()
    {
        var response = await _http
            .GetFromJsonAsync<PendingOrdersResponse>(
                "http://localhost:5000/api/orders/pending-count");

        return response!.pendingOrders;
    }

    [McpServerTool(Name = "get_daily_revenue"), Description("Retorna o faturamento total de um dia")   ]
    public async Task<decimal> GetDailyRevenue(DateTime date)
    {
        var response = await _http
            .GetFromJsonAsync<DailyRevenueResponse>(
                $"http://localhost:5000/api/orders/daily-revenue?date={date:yyyy-MM-dd}");

        return response!.revenue;
    }

    private record PendingOrdersResponse(int pendingOrders);
    private record DailyRevenueResponse(decimal revenue);
}
