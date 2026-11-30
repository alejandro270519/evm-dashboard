using Microsoft.EntityFrameworkCore;
using EVMBackend.Datos;
using EVMBackend.Servicios;

var builder = WebApplicationBuilder.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<ContextoBaseDatos>(opciones =>
    opciones.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<CalculadoraEVM>();
builder.Services.AddScoped<ServicioProyectoEVM>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Dashboard EVM - API", Version = "v1.0.0" });
});

builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("PermitirVue", politica =>
    {
        politica.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var aplicacion = builder.Build();

if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.UseSwagger();
    aplicacion.UseSwaggerUI();
}

aplicacion.UseHttpsRedirection();
aplicacion.UseCors("PermitirVue");
aplicacion.UseAuthorization();
aplicacion.MapControllers();

aplicacion.Run();
