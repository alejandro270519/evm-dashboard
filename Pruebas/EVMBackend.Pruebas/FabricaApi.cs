using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using EVMBackend.Datos;

namespace EVMBackend.Pruebas
{
    public class FabricaApi : WebApplicationFactory<Program>
    {
        private readonly string _nombreBaseDatos = Guid.NewGuid().ToString();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(servicios =>
            {
                var opcionesOriginales = servicios.Single(d => d.ServiceType == typeof(DbContextOptions<ContextoBaseDatos>));
                servicios.Remove(opcionesOriginales);
                servicios.AddDbContext<ContextoBaseDatos>(opciones => opciones.UseInMemoryDatabase(_nombreBaseDatos));
            });
        }
    }
}
