using Microsoft.AspNetCore.Mvc.Rendering;

namespace TelevisionCatalog.Web.ViewModels;

public class TelevisionFilterViewModel
{
    public string? Search { get; set; }

    public long? TechnologyId { get; set; }
    public long? OperatingSystemId { get; set; }

    public decimal? MinDiagonal { get; set; }
    public decimal? MaxDiagonal { get; set; }

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public int? MinProductionYear { get; set; }
    public int? MaxProductionYear { get; set; }

    public List<SelectListItem> Technologies { get; set; } = new();
    public List<SelectListItem> OperatingSystems { get; set; } = new();

    // Пагинация
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    public int TotalItems { get; set; }

    public int TotalPages =>
        (int)Math.Ceiling(TotalItems / (double)PageSize);

    public List<TelevisionListItemViewModel> Televisions { get; set; } = new();
    
    // Сортировка
    public string SortBy { get; set; } = "id";
    public string SortOrder { get; set; } = "asc";
}