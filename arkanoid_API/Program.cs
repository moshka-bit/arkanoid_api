using arkanoid_API.DatabaseContext;
using arkanoid_API.Interfaces;
using arkanoid_API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ContextDb>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// Всегда включаем Swagger, не только в Development
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Arkanoid API V1");
    c.RoutePrefix = "swagger"; // или string.Empty для корневого URL
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run();