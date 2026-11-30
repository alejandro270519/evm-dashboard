using EVMBackend.Datos;
using EVMBackend.Servicios;
using Microsoft.EntityFrameworkCore;

const string PoliticaCorsFrontend = "PermitirFrontend";
const string RutaDocumentacion = "swagger-ui";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ContextoBaseDatos>(opciones =>
    opciones.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<CalculadoraEVM>();
builder.Services.AddScoped<ConstructorRespuestas>();
builder.Services.AddScoped<ServicioProyectos>();
builder.Services.AddScoped<ServicioActividades>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    var archivoDocumentacion = Path.Combine(AppContext.BaseDirectory, $"{typeof(Program).Assembly.GetName().Name}.xml");
    opciones.IncludeXmlComments(archivoDocumentacion);
});

builder.Services.AddCors(opciones =>
    opciones.AddPolicy(PoliticaCorsFrontend, politica => politica
        .SetIsOriginAllowed(origen => new Uri(origen).IsLoopback)
        .AllowAnyMethod()
        .AllowAnyHeader()));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(opciones => opciones.RoutePrefix = RutaDocumentacion);

app.UseCors(PoliticaCorsFrontend);
app.MapControllers();

app.Run();

public partial class Program;
