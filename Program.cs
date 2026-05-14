using Microsoft.EntityFrameworkCore;
using WebSegundocorte.Data;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Registrar el DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Usar MVC con vistas
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapDefaultControllerRoute();

// Crear la base de datos local y sembrar datos iniciales para Libreria
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        // Crear la base de datos si no existe
        context.Database.EnsureCreated();

        // Sembrar datos iniciales
        if (!context.Librerias.Any())
        {
            context.Librerias.AddRange(
                new WebSegundocorte.Models.Libreria { Nombre = "Libreria Central", Direccion = "Calle Principal 123", Ciudad = "Ciudad" },
                new WebSegundocorte.Models.Libreria { Nombre = "Libreria Norte", Direccion = "Avenida Norte 45", Ciudad = "Ciudad" }
            );
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        // No detener la aplicación por fallos de semilla
        Console.WriteLine($"Error creando/sembrando la base de datos: {ex.Message}");
    }
}

app.Run();
