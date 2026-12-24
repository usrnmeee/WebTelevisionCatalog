namespace TelevisionCatalog.Web.ViewModels;

public class TelevisionListItemViewModel
{
    public long Id { get; set; }

    public string Manufacturer { get; set; } = "";
    public string Model { get; set; } = "";
    public string Technology { get; set; } = "";

    public int ResolutionWidth { get; set; }
    public int ResolutionHeight { get; set; }

    public string OperatingSystem { get; set; } = "";

    public decimal Diagonal { get; set; }
    public decimal Price { get; set; }

    public int ProductionYear { get; set; }
}