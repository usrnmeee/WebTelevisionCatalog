using Microsoft.EntityFrameworkCore;
using TelevisionCatalog.Web.Data;

var builder = WebApplication.CreateBuilder(args);


Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");
Console.WriteLine($"UserSecretsId: {builder.Configuration["UserSecretsId"] ?? "не найден"}");
Console.WriteLine($"ConnectionString exists: {!string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("DefaultConnection"))}");



builder.Services.AddControllersWithViews(options =>
{
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(
        _ => "Выберите значение из списка.");

    options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(
        value => $"Значение «{value}» имеет неверный формат.");

    options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(
        field => $"Поле «{field}» должно содержать число.");
});

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Строка подключения DefaultConnection не задана.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));


// Подключение MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Обработка ошибок
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Маршрут по умолчанию
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();