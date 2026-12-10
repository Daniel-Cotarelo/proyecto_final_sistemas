using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SportReserve.Servidor.Datos;

// =====================================================================
//  PUNTO DE ENTRADA DEL SERVIDOR (ASP.NET Core Web API)
//  1) Registrar servicios: controladores, Swagger, base de datos, almacén
//  2) Crear la base de datos si no existe
//  3) Configurar el pipeline HTTP y arrancar en http://localhost:5068
// =====================================================================

var builder = WebApplication.CreateBuilder(args);

// ---------- 1) Servicios ----------

// Controladores REST. Los enum viajan como texto ("Padel") en vez de número (0):
// así el JSON es legible y el cliente generado desde OpenAPI tiene un enum con nombres.
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Swagger / OpenAPI: genera /swagger/v1/swagger.json (el "contrato" de la API)
// y la página de pruebas /swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SportReserve API",
        Version = "v1",
        Description = "API REST para gestionar instalaciones deportivas y sus reservas. " +
                      "Proyecto final de Sistemas Distribuidos y Programación en Paralelo."
    });

    // Usa los comentarios /// de controladores y modelos como descripciones en Swagger
    string xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(xml)) c.IncludeXmlComments(xml);
});

// Base de datos SQLite con Entity Framework Core.
// La ruta del fichero .db se calcula desde la carpeta del proyecto para que no dependa
// de desde dónde se arranque el servidor.
var cadena = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("SportReserve") ?? "Data Source=Datos/sportreserve.db");
if (!Path.IsPathRooted(cadena.DataSource))
    cadena.DataSource = Path.Combine(builder.Environment.ContentRootPath, cadena.DataSource);
Directory.CreateDirectory(Path.GetDirectoryName(cadena.DataSource)!);

// AddDbContext lo registra como "Scoped": un contexto (y una conexión) NUEVO por cada petición HTTP.
builder.Services.AddDbContext<SportReserveContext>(o => o.UseSqlite(cadena.ToString()));

// AlmacenDatos usa el contexto, así que también es Scoped (uno por petición).
// El semáforo que comparten todas las peticiones es "static" dentro de AlmacenDatos.
builder.Services.AddScoped<AlmacenDatos>();

var app = builder.Build();

// ---------- 2) Crear la base de datos (tablas + datos iniciales) si no existe ----------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SportReserveContext>();
    await db.Database.EnsureCreatedAsync();
    app.Logger.LogInformation("Base de datos SQLite en: {Ruta}", cadena.DataSource);
}

// ---------- 3) Pipeline HTTP ----------

// Registro de cada petición a la API en la consola del servidor:
//   [10:31:05] GET    /api/reservas/disponibilidad?instalacionId=1&fecha=2026-12-15 -> 200 (4 ms)
// Así se ve en directo qué endpoint usa el cliente en cada momento (por ejemplo, el refresco cada 5 s).
app.Use(async (contexto, siguiente) =>
{
    var cronometro = System.Diagnostics.Stopwatch.StartNew();
    await siguiente();
    if (contexto.Request.Path.StartsWithSegments("/api"))
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {contexto.Request.Method,-6} {contexto.Request.Path}{contexto.Request.QueryString} -> {contexto.Response.StatusCode} ({cronometro.ElapsedMilliseconds} ms)");
});

app.UseSwagger();       // publica /swagger/v1/swagger.json
app.UseSwaggerUI(c =>   // página interactiva /swagger
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "SportReserve API v1");
    c.DocumentTitle = "SportReserve API";
});

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapControllers();

app.Run();
