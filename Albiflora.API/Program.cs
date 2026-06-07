using Albiflora.API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. БД
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. CORS - добавляем порт Докера (3000)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.WithOrigins("http://localhost:3000", "http://localhost:5173", "https://localhost:62319")
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials()); // Важно для передачи кук/токенов, если понадобятся
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Включаем редирект на HTTPS ТОЛЬКО если мы не в Докере (проверяем по переменной окружения)
if (Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") != "true")
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
// ПОРЯДОК ВАЖЕН:
app.UseRouting();

app.UseCors("AllowReactApp"); // Теперь пустит фронтенд с порта 3000

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


// Автоматический накат миграций при старте контейнера
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();

    int retryCount = 0;
    bool success = false;

    while (retryCount < 5 && !success) // Пробуем 5 раз
    {
        try
        {
            context.Database.Migrate();
            Console.WriteLine("--> База данных Albiflora успешно инициализирована!");
            success = true;
        }
        catch (Exception ex)
        {
            retryCount++;
            Console.WriteLine($"--> База еще не готова (попытка {retryCount}/5). Ошибка: {ex.Message}");
            Thread.Sleep(5000); // Ждем 5 секунд перед следующей попыткой
        }
    }

    if (!success)
    {
        Console.WriteLine("--> Не удалось подключиться к базе после 5 попыток. Приложение запущено без БД.");
    }
}

app.Run();