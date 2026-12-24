namespace TelevisionCatalog.Web.Models;

public class Television
{
    public long Id { get; set; }

    public long ManufacturerId { get; set; }
    public long TechnologyId { get; set; }
    public long ResolutionId { get; set; }
    public long OsId { get; set; }

    public string Model { get; set; } = "";

    public decimal Diagonal { get; set; }
    public decimal Price { get; set; }

    public int ProductionYear { get; set; }
}