
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TelevisionCatalog.Web.Data;
using TelevisionCatalog.Web.Models;
using TelevisionCatalog.Web.ViewModels;

namespace TelevisionCatalog.Web.Controllers;

public class DictionariesController : Controller
{
    private readonly ApplicationDbContext _context;

    private const string ManufacturerType = "manufacturers";
    private const string TechnologyType = "technologies";
    private const string ResolutionType = "resolutions";
    private const string OperatingSystemType = "operating-systems";

    public DictionariesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Главная страница справочников
    public IActionResult Index()
    {
        return View();
    }

    // Список записей выбранного справочника
    public async Task<IActionResult> List(string type)
    {
        type = NormalizeType(type);

        var title = GetTitle(type);

        if (title == null)
            return NotFound();

        var model = new DictionaryListViewModel
        {
            Type = type,
            Title = title
        };

        switch (type)
        {
            case ManufacturerType:
                model.Items = await _context.Manufacturers
                    .AsNoTracking()
                    .OrderBy(x => x.Name)
                    .Select(x => new DictionaryEntryViewModel
                    {
                        Id = x.Id,
                        Name = x.Name
                    })
                    .ToListAsync();
                break;

            case TechnologyType:
                model.Items = await _context.DisplayTechnologies
                    .AsNoTracking()
                    .OrderBy(x => x.Name)
                    .Select(x => new DictionaryEntryViewModel
                    {
                        Id = x.Id,
                        Name = x.Name
                    })
                    .ToListAsync();
                break;

            case ResolutionType:
                model.Items = await _context.Resolutions
                    .AsNoTracking()
                    .OrderBy(x => x.Width)
                    .ThenBy(x => x.Height)
                    .Select(x => new DictionaryEntryViewModel
                    {
                        Id = x.Id,
                        Width = x.Width,
                        Height = x.Height
                    })
                    .ToListAsync();
                break;

            case OperatingSystemType:
                model.Items = await _context.OperatingSystems
                    .AsNoTracking()
                    .OrderBy(x => x.Name)
                    .Select(x => new DictionaryEntryViewModel
                    {
                        Id = x.Id,
                        Name = x.Name
                    })
                    .ToListAsync();
                break;
        }

        return View(model);
    }

    // Открытие формы добавления
    [HttpGet]
    public IActionResult Create(string type)
    {
        type = NormalizeType(type);

        var title = GetTitle(type);

        if (title == null)
            return NotFound();

        var model = new DictionaryFormViewModel
        {
            Type = type,
            Title = title
        };

        return View("Form", model);
    }

    // Сохранение новой записи
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(Prefix = "")] DictionaryFormViewModel model)
    {
        var type = NormalizeType(model.Type);
        var title = GetTitle(type);

        if (title == null)
            return NotFound();

        model.Type = type;
        model.Title = title;

        ValidateForm(model, type);

        if (!ModelState.IsValid)
            return View("Form", model);

        switch (type)
        {
            case ManufacturerType:
                _context.Manufacturers.Add(new Manufacturer
                {
                    Name = model.Name!.Trim()
                });
                break;

            case TechnologyType:
                _context.DisplayTechnologies.Add(new DisplayTechnology
                {
                    Name = model.Name!.Trim()
                });
                break;

            case ResolutionType:
                _context.Resolutions.Add(new Resolution
                {
                    Width = model.Width!.Value,
                    Height = model.Height!.Value
                });
                break;

            case OperatingSystemType:
                _context.OperatingSystems.Add(new TelevisionOperatingSystem
                {
                    Name = model.Name!.Trim()
                });
                break;
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Запись успешно добавлена.";

        return RedirectToAction(nameof(List), new { type });
    }

    // Открытие формы редактирования
    [HttpGet]
    public async Task<IActionResult> Edit(long id, string type)
    {
        type = NormalizeType(type);

        var title = GetTitle(type);

        if (title == null)
            return NotFound();

        var model = new DictionaryFormViewModel
        {
            Id = id,
            Type = type,
            Title = title
        };

        switch (type)
        {
            case ManufacturerType:
                var manufacturer = await _context.Manufacturers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (manufacturer == null)
                    return NotFound();

                model.Name = manufacturer.Name;
                break;

            case TechnologyType:
                var technology = await _context.DisplayTechnologies
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (technology == null)
                    return NotFound();

                model.Name = technology.Name;
                break;

            case ResolutionType:
                var resolution = await _context.Resolutions
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (resolution == null)
                    return NotFound();

                model.Width = resolution.Width;
                model.Height = resolution.Height;
                break;

            case OperatingSystemType:
                var operatingSystem = await _context.OperatingSystems
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (operatingSystem == null)
                    return NotFound();

                model.Name = operatingSystem.Name;
                break;
        }

        return View("Form", model);
    }

    // Сохранение изменений
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [Bind(Prefix = "")] DictionaryFormViewModel model)
    {
        var type = NormalizeType(model.Type);
        var title = GetTitle(type);

        if (title == null)
            return NotFound();

        model.Type = type;
        model.Title = title;

        ValidateForm(model, type);

        if (!ModelState.IsValid)
            return View("Form", model);

        switch (type)
        {
            case ManufacturerType:
                var manufacturer = await _context.Manufacturers
                    .FirstOrDefaultAsync(x => x.Id == model.Id);

                if (manufacturer == null)
                    return NotFound();

                manufacturer.Name = model.Name!.Trim();
                break;

            case TechnologyType:
                var technology = await _context.DisplayTechnologies
                    .FirstOrDefaultAsync(x => x.Id == model.Id);

                if (technology == null)
                    return NotFound();

                technology.Name = model.Name!.Trim();
                break;

            case ResolutionType:
                var resolution = await _context.Resolutions
                    .FirstOrDefaultAsync(x => x.Id == model.Id);

                if (resolution == null)
                    return NotFound();

                resolution.Width = model.Width!.Value;
                resolution.Height = model.Height!.Value;
                break;

            case OperatingSystemType:
                var operatingSystem = await _context.OperatingSystems
                    .FirstOrDefaultAsync(x => x.Id == model.Id);

                if (operatingSystem == null)
                    return NotFound();

                operatingSystem.Name = model.Name!.Trim();
                break;
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Изменения успешно сохранены.";

        return RedirectToAction(nameof(List), new { type });
    }

    // Удаление записи
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id, string type)
    {
        type = NormalizeType(type);

        if (GetTitle(type) == null)
            return NotFound();

        // Проверяем, используется ли запись телевизорами
        var isUsed = type switch
        {
            ManufacturerType => await _context.Televisions
                .AnyAsync(x => x.ManufacturerId == id),

            TechnologyType => await _context.Televisions
                .AnyAsync(x => x.TechnologyId == id),

            ResolutionType => await _context.Televisions
                .AnyAsync(x => x.ResolutionId == id),

            OperatingSystemType => await _context.Televisions
                .AnyAsync(x => x.OsId == id),

            _ => false
        };

        if (isUsed)
        {
            TempData["ErrorMessage"] =
                "Нельзя удалить эту запись: она используется в каталоге телевизоров.";

            return RedirectToAction(nameof(List), new { type });
        }

        switch (type)
        {
            case ManufacturerType:
                var manufacturer = await _context.Manufacturers
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (manufacturer == null)
                    return NotFound();

                _context.Manufacturers.Remove(manufacturer);
                break;

            case TechnologyType:
                var technology = await _context.DisplayTechnologies
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (technology == null)
                    return NotFound();

                _context.DisplayTechnologies.Remove(technology);
                break;

            case ResolutionType:
                var resolution = await _context.Resolutions
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (resolution == null)
                    return NotFound();

                _context.Resolutions.Remove(resolution);
                break;

            case OperatingSystemType:
                var operatingSystem = await _context.OperatingSystems
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (operatingSystem == null)
                    return NotFound();

                _context.OperatingSystems.Remove(operatingSystem);
                break;
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Запись успешно удалена.";

        return RedirectToAction(nameof(List), new { type });
    }

    // Проверка заполнения формы
    private void ValidateForm(DictionaryFormViewModel model, string type)
    {
        if (type == ResolutionType)
        {
            if (!model.Width.HasValue)
                ModelState.AddModelError(nameof(model.Width), "Укажите ширину разрешения.");

            if (!model.Height.HasValue)
                ModelState.AddModelError(nameof(model.Height), "Укажите высоту разрешения.");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(model.Name))
                ModelState.AddModelError(nameof(model.Name), "Введите название.");
        }
    }

    // Нормализация типа справочника
    private static string NormalizeType(string? type)
    {
        return type?.Trim().ToLowerInvariant() ?? "";
    }

    // Получение названия справочника
    private static string? GetTitle(string type)
    {
        return type switch
        {
            ManufacturerType => "Производители",
            TechnologyType => "Технологии экранов",
            ResolutionType => "Разрешения",
            OperatingSystemType => "Операционные системы",
            _ => null
        };
    }
}
