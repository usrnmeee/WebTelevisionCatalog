namespace TelevisionCatalog.Web.ViewModels;

public class DictionaryListViewModel
{
    public string Type { get; set; } = "";

    public string Title { get; set; } = "";

    public List<DictionaryEntryViewModel> Items { get; set; } = new();
}