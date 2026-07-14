using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Facturacion.Repositories;
using MiniErp.Backend.Modules.Facturacion.Services;
using MiniErp.Backend.Modules.Bancos.Repositories;
using MiniErp.Backend.Modules.Bancos.Services;
using MiniErp.Backend.Shared.Messaging;
using MiniErp.Backend.Modules.Biblioteca.Repositories;
using MiniErp.Backend.Modules.Biblioteca.Services;

using MiniErp.Backend.Modules.Seguridad.Repositories;
using MiniErp.Backend.Modules.Seguridad.Services;

var builder = WebApplication.CreateBuilder(args);

var puerto = args.Length > 0 ? args[0] : "5000";

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(int.Parse(puerto));
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Facturación
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<ClienteService>();

builder.Services.AddScoped<ProductoRepository>();
builder.Services.AddScoped<ProductoService>();

builder.Services.AddScoped<FacturaService>();
builder.Services.AddScoped<ReporteFacturacionService>();

// Bancos
builder.Services.AddScoped<BancoRepository>();
builder.Services.AddScoped<BancoService>();

builder.Services.AddScoped<TipoMovimientoRepository>();
builder.Services.AddScoped<TipoMovimientoService>();

builder.Services.AddScoped<MovimientoBancarioService>();
builder.Services.AddScoped<ReporteBancosService>();

// Biblioteca
builder.Services.AddScoped<AutorRepository>();
builder.Services.AddScoped<AutorService>();

builder.Services.AddScoped<LibroRepository>();
builder.Services.AddScoped<LibroService>();

builder.Services.AddScoped<PrestamoService>();
builder.Services.AddScoped<ReporteBibliotecaService>();

// SEGURIDAD
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<LoginService>();

// RabbitMQ
builder.Services.AddScoped<RabbitMQPublisher>();
builder.Services.AddScoped<RabbitMQImportService>();
//builder.Services.AddHostedService<RabbitMQConsumer>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseStaticFiles();

app.MapControllers();

app.MapGet("/api/erp/estado", () => new
{
    Modulo = "ERP - Facturacion y Bancos",
    Mensaje = "Hola desde el backend",
    InstanciaConfigurada = puerto,
    HoraServidor = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
});

app.MapGet("/api/erp/salud", () => Results.Ok());

app.MapGet("/facturacion", async () =>
{
    var nombreServidor = puerto switch
    {
        "5001" => "SERVIDOR 01 - VERDE",
        "5002" => "SERVIDOR 02 - AZUL",
        "5003" => "SERVIDOR 03 - AMARILLO",
        _ => "SERVIDOR DESCONOCIDO"
    };

    var color = puerto switch
    {
        "5001" => "#198754",
        "5002" => "#0d6efd",
        "5003" => "#ffc107",
        _ => "#6c757d"
    };

    var rutaHtml = Path.Combine(app.Environment.WebRootPath, "facturacion.html");

    var html = await File.ReadAllTextAsync(rutaHtml);

    html = html.Replace("</body>",
        $"""
        <script>
            configurarServidor('{nombreServidor}', '{color}');
        </script>
        </body>
        """);

    return Results.Content(html, "text/html");
});

app.Run();