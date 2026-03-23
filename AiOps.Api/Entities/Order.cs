namespace AiOps.Api.Entities;

public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public bool IsPending { get; set; }
    public DateTime CreatedAt { get; set; }
}
