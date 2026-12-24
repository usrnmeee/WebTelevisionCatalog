using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TelevisionCatalog.Web.ViewModels;

public class TelevisionFormViewModel
{
    public long Id { get; set; }
    
    [Range(1, long.MaxValue, ErrorMessage = "Выберите производителя.")]
    public long ManufacturerId { get; set; }

    [Required(ErrorMessage = "Укажите модель телевизора.")]
    [StringLength(100, ErrorMessage = "Название модели не должно превышать 100 символов.")]
    public string Model { get; set; } = "";

    [Range(1, long.MaxValue, ErrorMessage = "Выберите технологию экрана.")]
    public long TechnologyId { get; set; }

    [Range(1, long.MaxValue, ErrorMessage = "Выберите разрешение.")]
    public long ResolutionId { get; set; }

    [Range(1, long.MaxValue, ErrorMessage = "Выберите операционную систему.")]
    public long OperatingSystemId { get; set; }

    [Range(typeof(decimal), "0.1", "200",
        ErrorMessage = "Диагональ должна быть больше 0.",
        ParseLimitsInInvariantCulture = true)]    public decimal Diagonal { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Укажите корректную цену.")]
    public decimal Price { get; set; }

    [Range(1900, 2100, ErrorMessage = "Укажите корректный год выпуска.")]
    public int ProductionYear { get; set; }

    public List<SelectListItem> Manufacturers { get; set; } = new();
    public List<SelectListItem> Technologies { get; set; } = new();
    public List<SelectListItem> Resolutions { get; set; } = new();
    public List<SelectListItem> OperatingSystems { get; set; } = new();
}