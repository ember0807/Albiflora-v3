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
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate(); // Сама создаст базу и применит твой DbSeeder
        Console.WriteLine("--> База данных Albiflora успешно инициализирована и заполнена!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"--> Ошибка инициализации базы: {ex.Message}");
    }
}

app.Run();