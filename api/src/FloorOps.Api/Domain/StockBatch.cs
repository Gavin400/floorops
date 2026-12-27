namespace FloorOps.Api.Domain;

public class StockBatch
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    public int Quantity { get; set; }
    public DateOnly? ExpiryDate { get; set; }   // empty for things that don't expire
    public DateTime ReceivedAt { get; set; }

    public byte[] RowVersion { get; set; } = [];
}