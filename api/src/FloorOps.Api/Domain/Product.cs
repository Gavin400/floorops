using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FloorOps.Api.Domain
{
    public class Product
    {
    
    public int Id { get; set; }
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Brand { get; set; } = "";
    public TemperatureZone Zone { get; set; }
    public decimal PackSize { get; set; }
    public string Unit { get; set; } = "g";
    public decimal Price { get; set; }

    public bool IsVegan { get; set; }
    public bool IsGlutenFree { get; set; }
    public bool IsOrganic { get; set; }
    }
}