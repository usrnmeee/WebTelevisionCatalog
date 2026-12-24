namespace TelevisionCatalog.Web.ViewModels;

public class DictionaryEntryViewModel
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public int? Width { get; set; }

    public int? Height { get; set; }
}