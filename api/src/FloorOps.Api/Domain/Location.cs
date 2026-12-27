namespace FloorOps.Api.Domain;

public class Location
{
    public int Id { get; set; }
    public string Code { get; set; } = "";   // e.g. "C-03-2" = aisle C, rack 3, level 2
    public string Aisle { get; set; } = "";
    public TemperatureZone Zone { get; set; }
}