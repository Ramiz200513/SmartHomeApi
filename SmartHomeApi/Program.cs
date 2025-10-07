using Microsoft.EntityFrameworkCore;
using SmartHomeApi.Data;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ✅ Подключение базы данных
builder.Services.AddDbContext<SmartHomeContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ Настройка CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy
                .AllowAnyOrigin()   // Разрешаем любые источники (можно ограничить IP)
                .AllowAnyMethod()   // GET, POST, PUT, DELETE
                .AllowAnyHeader();  // Все заголовки
        });
});

// ✅ Контроллеры и Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SmartHome API", Version = "v1" });
});

var app = builder.Build();

// ✅ Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SmartHome API v1");
    });
}

app.UseHttpsRedirection();

// ✅ Подключаем CORS до Authorization
app.UseCors("AllowAll");

app.UseAuthorization();
app.MapControllers();

app.Run();
