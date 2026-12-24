using System.ComponentModel.DataAnnotations;

namespace TelevisionCatalog.Web.ViewModels;

public class DictionaryFormViewModel
{
    public long Id { get; set; }

    public string Type { get; set; } = "";

    public string Title { get; set; } = "";

    [StringLength(100, ErrorMessage = "Название не должно превышать 100 символов.")]
    public string? Name { get; set; }

    [Range(1, 10000, ErrorMessage = "Ширина должна быть положительным числом.")]
    public int? Width { get; set; }

    [Range(1, 10000, ErrorMessage = "Высота должна быть положительным числом.")]
    public int? Height { get; set; }
}