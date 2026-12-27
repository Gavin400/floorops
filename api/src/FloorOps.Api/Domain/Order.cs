namespace FloorOps.Api.Domain;

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public bool AllowSubstitutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderLine> Lines { get; set; } = new();
}

public class OrderLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public int PickedQuantity { get; set; }

    public int? SubstituteProductId { get; set; }
    public Product? SubstituteProduct { get; set; }
    public OrderLineStatus Status { get; set; } = OrderLineStatus.Open;
}