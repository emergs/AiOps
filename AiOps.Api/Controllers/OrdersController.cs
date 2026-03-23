using Microsoft.AspNetCore.Mvc;
using AiOps.Api.Services;

namespace AiOps.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    [HttpGet("pending-count")]
    public IActionResult GetPendingCount()
    {
        return Ok(new { pendingOrders = _service.GetPendingCount() });
    }

    [HttpGet("daily-revenue")]
    public IActionResult GetDailyRevenue([FromQuery] DateTime date)
    {
        return Ok(new { revenue = _service.GetDailyRevenue(date) });
    }
}
