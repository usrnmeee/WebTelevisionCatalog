
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TelevisionCatalog.Web.Data;
using TelevisionCatalog.Web.ViewModels;
using TelevisionCatalog.Web.Models;

namespace TelevisionCatalog.Web.Controllers;

public class CatalogController : Controller
{
    private readonly ApplicationDbContext _context;

    public CatalogController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(TelevisionFilterViewModel filter)
    {
        // Проверяем параметры пагинации
        int[] allowedPageSizes = { 10, 20, 50 };

        if (!allowedPageSizes.Contains(filter.PageSize))
        {
            filter.PageSize = 10;
        }

        if (filter.PageNumber < 1)
        {
            filter.PageNumber = 1;
        }
        
        // Проверяем поле сортировки
        string[] allowedSortFields =
        {
            "id",
            "manufacturer",
            "price",
            "diagonal",
            "year",
            "resolution"
        };

        if (!allowedSortFields.Contains(filter.SortBy))
        {
            filter.SortBy = "id";
        }

// Проверяем направление сортировки
        if (filter.SortOrder != "asc" && filter.SortOrder != "desc")
        {
            filter.SortOrder = "asc";
        }

        var query =
            from t in _context.Televisions
            join m in _context.Manufacturers
                on t.ManufacturerId equals m.Id
            join dt in _context.DisplayTechnologies
                on t.TechnologyId equals dt.Id
            join r in _context.Resolutions
                on t.ResolutionId equals r.Id
            join os in _context.OperatingSystems
                on t.OsId equals os.Id
            select new
            {
                Television = t,
                Manufacturer = m.Name,
                Technology = dt.Name,
                Resolution = r,
                OperatingSystem = os.Name
            };

        // Поиск по производителю и модели
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();

            query = query.Where(x =>
                EF.Functions.ILike(x.Manufacturer, $"%{search}%") ||
                EF.Functions.ILike(x.Television.Model, $"%{search}%"));
        }

        // Технология экрана
        if (filter.TechnologyId.HasValue)
        {
            query = query.Where(x =>
                x.Television.TechnologyId == filter.TechnologyId.Value);
        }

        // Операционная система
        if (filter.OperatingSystemId.HasValue)
        {
            query = query.Where(x =>
                x.Television.OsId == filter.OperatingSystemId.Value);
        }

        // Диагональ
        if (filter.MinDiagonal.HasValue)
        {
            query = query.Where(x =>
                x.Television.Diagonal >= filter.MinDiagonal.Value);
        }

        if (filter.MaxDiagonal.HasValue)
        {
            query = query.Where(x =>
                x.Television.Diagonal <= filter.MaxDiagonal.Value);
        }

        // Цена
        if (filter.MinPrice.HasValue)
        {
            query = query.Where(x =>
                x.Television.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(x =>
                x.Television.Price <= filter.MaxPrice.Value);
        }

        // Год выпуска
        if (filter.MinProductionYear.HasValue)
        {
            query = query.Where(x =>
                x.Television.ProductionYear >= filter.MinProductionYear.Value);
        }

        if (filter.MaxProductionYear.HasValue)
        {
            query = query.Where(x =>
                x.Television.ProductionYear <= filter.MaxProductionYear.Value);
        }

        // Считаем количество записей после фильтрации
        filter.TotalItems = await query.CountAsync();

        // Корректируем номер страницы, если он выходит за границы
        if (filter.TotalPages == 0)
        {
            filter.PageNumber = 1;
        }
        else if (filter.PageNumber > filter.TotalPages)
        {
            filter.PageNumber = filter.TotalPages;
        }

        // Формируем запрос с сортировкой
        var orderedQuery = filter.SortBy switch
        {
            "manufacturer" when filter.SortOrder == "desc" =>
                query.OrderByDescending(x => x.Manufacturer)
                    .ThenBy(x => x.Television.Id),

            "manufacturer" =>
                query.OrderBy(x => x.Manufacturer)
                    .ThenBy(x => x.Television.Id),

            "price" when filter.SortOrder == "desc" =>
                query.OrderByDescending(x => x.Television.Price)
                    .ThenBy(x => x.Television.Id),

            "price" =>
                query.OrderBy(x => x.Television.Price)
                    .ThenBy(x => x.Television.Id),

            "diagonal" when filter.SortOrder == "desc" =>
                query.OrderByDescending(x => x.Television.Diagonal)
                    .ThenBy(x => x.Television.Id),

            "diagonal" =>
                query.OrderBy(x => x.Television.Diagonal)
                    .ThenBy(x => x.Television.Id),

            "year" when filter.SortOrder == "desc" =>
                query.OrderByDescending(x => x.Television.ProductionYear)
                    .ThenBy(x => x.Television.Id),

            "year" =>
                query.OrderBy(x => x.Television.ProductionYear)
                    .ThenBy(x => x.Television.Id),

            "resolution" when filter.SortOrder == "desc" =>
                query.OrderByDescending(x => x.Resolution.Width)
                    .ThenByDescending(x => x.Resolution.Height)
                    .ThenBy(x => x.Television.Id),

            "resolution" =>
                query.OrderBy(x => x.Resolution.Width)
                    .ThenBy(x => x.Resolution.Height)
                    .ThenBy(x => x.Television.Id),

            "id" when filter.SortOrder == "desc" =>
                query.OrderByDescending(x => x.Television.Id),

            _ => query.OrderBy(x => x.Television.Id)
        };
        
        // Получаем только записи текущей страницы
        filter.Televisions = await orderedQuery
            .Select(x => new TelevisionListItemViewModel
            {
                Id = x.Television.Id,
                Manufacturer = x.Manufacturer,
                Model = x.Television.Model,
                Technology = x.Technology,
                ResolutionWidth = x.Resolution.Width,
                ResolutionHeight = x.Resolution.Height,
                OperatingSystem = x.OperatingSystem,
                Diagonal = x.Television.Diagonal,
                Price = x.Television.Price,
                ProductionYear = x.Television.ProductionYear
            })
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .AsNoTracking()
            .ToListAsync();

        // Заполняем выпадающие списки
        filter.Technologies = await _context.DisplayTechnologies
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            })
            .ToListAsync();

        filter.OperatingSystems = await _context.OperatingSystems
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            })
            .ToListAsync();

                return View(filter);
    }

    // Открытие формы добавления телевизора
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new TelevisionFormViewModel();

        await PopulateDictionariesAsync(model);

        return View(model);
    }

    // Сохранение нового телевизора
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "")] TelevisionFormViewModel model)
    {

        
        
        // Проверяем существование выбранных значений в справочниках
        if (!await _context.Manufacturers.AnyAsync(x => x.Id == model.ManufacturerId))
            ModelState.AddModelError(nameof(model.ManufacturerId), "Производитель не найден.");

        if (!await _context.DisplayTechnologies.AnyAsync(x => x.Id == model.TechnologyId))
            ModelState.AddModelError(nameof(model.TechnologyId), "Технология не найдена.");

        if (!await _context.Resolutions.AnyAsync(x => x.Id == model.ResolutionId))
            ModelState.AddModelError(nameof(model.ResolutionId), "Разрешение не найдено.");

        if (!await _context.OperatingSystems.AnyAsync(x => x.Id == model.OperatingSystemId))
            ModelState.AddModelError(nameof(model.OperatingSystemId), "Операционная система не найдена.");

        if (!ModelState.IsValid)
        {
            await PopulateDictionariesAsync(model);
            return View(model);
        }

        var television = new Television
        {
            ManufacturerId = model.ManufacturerId,
            Model = model.Model.Trim(),
            TechnologyId = model.TechnologyId,
            ResolutionId = model.ResolutionId,
            OsId = model.OperatingSystemId,
            Diagonal = model.Diagonal,
            Price = model.Price,
            ProductionYear = model.ProductionYear
        };

        _context.Televisions.Add(television);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    
    
    
    // Открытие формы редактирования
    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var television = await _context.Televisions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (television == null)
            return NotFound();

        var model = new TelevisionFormViewModel
        {
            Id = television.Id,
            ManufacturerId = television.ManufacturerId,
            Model = television.Model,
            TechnologyId = television.TechnologyId,
            ResolutionId = television.ResolutionId,
            OperatingSystemId = television.OsId,
            Diagonal = television.Diagonal,
            Price = television.Price,
            ProductionYear = television.ProductionYear
        };

        await PopulateDictionariesAsync(model);

        return View("Create", model);
    }

    // Сохранение изменений
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [Bind(Prefix = "")] TelevisionFormViewModel model)
    {
        var television = await _context.Televisions
            .FirstOrDefaultAsync(x => x.Id == model.Id);

        if (television == null)
            return NotFound();

        // Проверяем существование выбранных значений
        if (!await _context.Manufacturers.AnyAsync(x => x.Id == model.ManufacturerId))
            ModelState.AddModelError(nameof(model.ManufacturerId), "Производитель не найден.");

        if (!await _context.DisplayTechnologies.AnyAsync(x => x.Id == model.TechnologyId))
            ModelState.AddModelError(nameof(model.TechnologyId), "Технология не найдена.");

        if (!await _context.Resolutions.AnyAsync(x => x.Id == model.ResolutionId))
            ModelState.AddModelError(nameof(model.ResolutionId), "Разрешение не найдено.");

        if (!await _context.OperatingSystems.AnyAsync(x => x.Id == model.OperatingSystemId))
            ModelState.AddModelError(nameof(model.OperatingSystemId), "Операционная система не найдена.");

        if (!ModelState.IsValid)
        {
            await PopulateDictionariesAsync(model);
            return View("Create", model);
        }

        television.ManufacturerId = model.ManufacturerId;
        television.Model = model.Model.Trim();
        television.TechnologyId = model.TechnologyId;
        television.ResolutionId = model.ResolutionId;
        television.OsId = model.OperatingSystemId;
        television.Diagonal = model.Diagonal;
        television.Price = model.Price;
        television.ProductionYear = model.ProductionYear;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Данные телевизора успешно обновлены.";

        return RedirectToAction(nameof(Index));
    }

    // Удаление телевизора
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var television = await _context.Televisions
            .FirstOrDefaultAsync(x => x.Id == id);

        if (television == null)
            return NotFound();

        _context.Televisions.Remove(television);

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Телевизор успешно удалён.";

        return RedirectToAction(nameof(Index));
    }

    
    // Заполнение выпадающих списков
    private async Task PopulateDictionariesAsync(TelevisionFormViewModel model)
    {
        model.Manufacturers = await _context.Manufacturers
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            })
            .ToListAsync();

        model.Technologies = await _context.DisplayTechnologies
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            })
            .ToListAsync();

        var resolutions = await _context.Resolutions
            .AsNoTracking()
            .OrderBy(x => x.Width)
            .ThenBy(x => x.Height)
            .Select(x => new
            {
                x.Id,
                x.Width,
                x.Height
            })
            .ToListAsync();

        model.Resolutions = resolutions
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = $"{x.Width} × {x.Height}"
            })
            .ToList();

        model.OperatingSystems = await _context.OperatingSystems
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            })
            .ToListAsync();
    }
}