namespace FloorOps.Api.Domain;

public class WasteEvent
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int? StockBatchId { get; set; }      // empty when found under a rack
    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    public int Quantity { get; set; }
    public WasteReason Reason { get; set; }
    public WasteStage Stage { get; set; }
    public decimal UnitPrice { get; set; }      // price at the moment it was wasted
    public string? Note { get; set; }
    public string ReportedBy { get; set; } = "";
    public DateTime ReportedAt { get; set; }
}