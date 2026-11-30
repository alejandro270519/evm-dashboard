using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace EVMBackend.Pruebas
{
    public class ApiPruebas : IClassFixture<FabricaApi>
    {
        private const string RutaProyectos = "/api/proyectos";

        private static readonly object ProyectoValido = new { nombre = "Proyecto Demo", presupuestoTotal = 50000 };

        private static readonly object ActividadValida = new
        {
            nombre = "Actividad",
            presupuestoTotal = 10000,
            progresoPlaneado = 50,
            progresoActual = 40,
            costoReal = 5000
        };

        private readonly HttpClient _cliente;

        public ApiPruebas(FabricaApi fabrica)
        {
            _cliente = fabrica.CreateClient();
        }

        private static async Task<JsonElement> LeerJsonAsync(HttpResponseMessage respuesta)
        {
            return await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        }

        private async Task<int> CrearProyectoAsync()
        {
            var respuesta = await _cliente.PostAsJsonAsync(RutaProyectos, ProyectoValido);
            return (await LeerJsonAsync(respuesta)).GetProperty("id").GetInt32();
        }

        private async Task<int> CrearActividadAsync(int idProyecto)
        {
            var respuesta = await _cliente.PostAsJsonAsync($"{RutaProyectos}/{idProyecto}/actividades", ActividadValida);
            return (await LeerJsonAsync(respuesta)).GetProperty("id").GetInt32();
        }

        [Fact]
        public async Task PostProyectos_ConDatosValidos_Devuelve201ConElContratoDeRespuesta()
        {
            var respuesta = await _cliente.PostAsJsonAsync(RutaProyectos, ProyectoValido);

            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
            Assert.NotNull(respuesta.Headers.Location);
            var cuerpo = await LeerJsonAsync(respuesta);
            Assert.True(cuerpo.GetProperty("id").GetInt32() > 0);
            Assert.Equal("Proyecto Demo", cuerpo.GetProperty("nombre").GetString());
            Assert.Equal(50000m, cuerpo.GetProperty("presupuestoTotal").GetDecimal());
            Assert.Equal(JsonValueKind.Array, cuerpo.GetProperty("actividades").ValueKind);
            Assert.Equal("Sin actividades", cuerpo.GetProperty("metricasConsolidadas").GetProperty("interpretacionCosto").GetString());
        }

        [Theory]
        [InlineData("", 1000)]
        [InlineData("   ", 1000)]
        [InlineData("Proyecto", 0)]
        [InlineData("Proyecto", -5)]
        public async Task PostProyectos_ConDatosInvalidos_Devuelve400(string nombre, decimal presupuesto)
        {
            var respuesta = await _cliente.PostAsJsonAsync(RutaProyectos, new { nombre, presupuestoTotal = presupuesto });

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(JsonValueKind.Object, (await LeerJsonAsync(respuesta)).GetProperty("errors").ValueKind);
        }

        [Fact]
        public async Task GetProyectos_Devuelve200ConUnaLista()
        {
            await CrearProyectoAsync();

            var respuesta = await _cliente.GetAsync(RutaProyectos);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var cuerpo = await LeerJsonAsync(respuesta);
            Assert.Equal(JsonValueKind.Array, cuerpo.ValueKind);
            Assert.True(cuerpo.GetArrayLength() >= 1);
        }

        [Fact]
        public async Task GetProyectoPorId_Existente_Devuelve200ConMetricasConsolidadas()
        {
            var idProyecto = await CrearProyectoAsync();
            await CrearActividadAsync(idProyecto);

            var respuesta = await _cliente.GetAsync($"{RutaProyectos}/{idProyecto}");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var metricas = (await LeerJsonAsync(respuesta)).GetProperty("metricasConsolidadas");
            Assert.Equal(5000m, metricas.GetProperty("valorPlaneado").GetDecimal());
            Assert.Equal(4000m, metricas.GetProperty("valorGanado").GetDecimal());
            Assert.Equal(5000m, metricas.GetProperty("costoReal").GetDecimal());
            Assert.Equal(-1000m, metricas.GetProperty("varianzaCosto").GetDecimal());
            Assert.Equal(-1000m, metricas.GetProperty("varianzaCronograma").GetDecimal());
            Assert.Equal(0.8m, metricas.GetProperty("indiceCosto").GetDecimal());
            Assert.Equal(0.8m, metricas.GetProperty("indiceCronograma").GetDecimal());
            Assert.Equal(12500m, metricas.GetProperty("costoEstimadoFinal").GetDecimal());
            Assert.Equal(-2500m, metricas.GetProperty("varianzaFinal").GetDecimal());
            Assert.Equal("Sobre presupuesto", metricas.GetProperty("interpretacionCosto").GetString());
            Assert.Equal("Atrasado", metricas.GetProperty("interpretacionCronograma").GetString());
        }

        [Fact]
        public async Task GetProyectoPorId_Inexistente_Devuelve404()
        {
            var respuesta = await _cliente.GetAsync($"{RutaProyectos}/9999");

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task PutProyecto_ConDatosValidos_Devuelve200ConLosDatosNuevos()
        {
            var idProyecto = await CrearProyectoAsync();

            var respuesta = await _cliente.PutAsJsonAsync($"{RutaProyectos}/{idProyecto}", new { nombre = "Renombrado", presupuestoTotal = 80000 });

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var cuerpo = await LeerJsonAsync(respuesta);
            Assert.Equal("Renombrado", cuerpo.GetProperty("nombre").GetString());
            Assert.Equal(80000m, cuerpo.GetProperty("presupuestoTotal").GetDecimal());
        }

        [Fact]
        public async Task PutProyecto_ConDatosInvalidos_Devuelve400()
        {
            var idProyecto = await CrearProyectoAsync();

            var respuesta = await _cliente.PutAsJsonAsync($"{RutaProyectos}/{idProyecto}", new { nombre = "", presupuestoTotal = 100 });

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task PutProyecto_Inexistente_Devuelve404()
        {
            var respuesta = await _cliente.PutAsJsonAsync($"{RutaProyectos}/9999", ProyectoValido);

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task DeleteProyecto_Existente_Devuelve204YLuegoEs404()
        {
            var idProyecto = await CrearProyectoAsync();

            var eliminado = await _cliente.DeleteAsync($"{RutaProyectos}/{idProyecto}");
            var consultado = await _cliente.GetAsync($"{RutaProyectos}/{idProyecto}");

            Assert.Equal(HttpStatusCode.NoContent, eliminado.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, consultado.StatusCode);
        }

        [Fact]
        public async Task DeleteProyecto_Inexistente_Devuelve404()
        {
            var respuesta = await _cliente.DeleteAsync($"{RutaProyectos}/9999");

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task PostActividades_ConDatosValidos_Devuelve201ConElContratoDeRespuesta()
        {
            var idProyecto = await CrearProyectoAsync();

            var respuesta = await _cliente.PostAsJsonAsync($"{RutaProyectos}/{idProyecto}/actividades", ActividadValida);

            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
            Assert.NotNull(respuesta.Headers.Location);
            var cuerpo = await LeerJsonAsync(respuesta);
            Assert.Equal("Actividad", cuerpo.GetProperty("nombre").GetString());
            Assert.Equal(10000m, cuerpo.GetProperty("presupuestoTotal").GetDecimal());
            Assert.Equal(50m, cuerpo.GetProperty("progresoPlaneado").GetDecimal());
            Assert.Equal(40m, cuerpo.GetProperty("progresoActual").GetDecimal());
            Assert.Equal(5000m, cuerpo.GetProperty("costoReal").GetDecimal());
            var metricas = cuerpo.GetProperty("metricas");
            Assert.Equal(0.8m, metricas.GetProperty("indiceCosto").GetDecimal());
            Assert.Equal(12500m, metricas.GetProperty("costoEstimadoFinal").GetDecimal());
        }

        [Theory]
        [InlineData("", 1000, 50, 40, 100)]
        [InlineData("Act", 0, 50, 40, 100)]
        [InlineData("Act", 1000, 101, 40, 100)]
        [InlineData("Act", 1000, -1, 40, 100)]
        [InlineData("Act", 1000, 50, 101, 100)]
        [InlineData("Act", 1000, 50, -1, 100)]
        [InlineData("Act", 1000, 50, 40, -1)]
        public async Task PostActividades_ConDatosInvalidos_Devuelve400(string nombre, decimal presupuesto, decimal planeado, decimal real, decimal costo)
        {
            var idProyecto = await CrearProyectoAsync();
            var solicitud = new { nombre, presupuestoTotal = presupuesto, progresoPlaneado = planeado, progresoActual = real, costoReal = costo };

            var respuesta = await _cliente.PostAsJsonAsync($"{RutaProyectos}/{idProyecto}/actividades", solicitud);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task PostActividades_EnProyectoInexistente_Devuelve404()
        {
            var respuesta = await _cliente.PostAsJsonAsync($"{RutaProyectos}/9999/actividades", ActividadValida);

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task GetActividades_Devuelve200ConLasActividadesDelProyecto()
        {
            var idProyecto = await CrearProyectoAsync();
            await CrearActividadAsync(idProyecto);

            var respuesta = await _cliente.GetAsync($"{RutaProyectos}/{idProyecto}/actividades");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Equal(1, (await LeerJsonAsync(respuesta)).GetArrayLength());
        }

        [Fact]
        public async Task GetActividades_ProyectoInexistente_Devuelve404()
        {
            var respuesta = await _cliente.GetAsync($"{RutaProyectos}/9999/actividades");

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task GetActividadPorId_Existente_Devuelve200()
        {
            var idProyecto = await CrearProyectoAsync();
            var idActividad = await CrearActividadAsync(idProyecto);

            var respuesta = await _cliente.GetAsync($"{RutaProyectos}/{idProyecto}/actividades/{idActividad}");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Equal(idActividad, (await LeerJsonAsync(respuesta)).GetProperty("id").GetInt32());
        }

        [Fact]
        public async Task GetActividadPorId_Inexistente_Devuelve404()
        {
            var idProyecto = await CrearProyectoAsync();

            var respuesta = await _cliente.GetAsync($"{RutaProyectos}/{idProyecto}/actividades/9999");

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task PutActividad_ConDatosValidos_Devuelve200ConMetricasRecalculadas()
        {
            var idProyecto = await CrearProyectoAsync();
            var idActividad = await CrearActividadAsync(idProyecto);
            var solicitud = new { nombre = "Editada", presupuestoTotal = 10000, progresoPlaneado = 50, progresoActual = 60, costoReal = 4000 };

            var respuesta = await _cliente.PutAsJsonAsync($"{RutaProyectos}/{idProyecto}/actividades/{idActividad}", solicitud);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var cuerpo = await LeerJsonAsync(respuesta);
            Assert.Equal("Editada", cuerpo.GetProperty("nombre").GetString());
            Assert.Equal(1.5m, cuerpo.GetProperty("metricas").GetProperty("indiceCosto").GetDecimal());
        }

        [Fact]
        public async Task PutActividad_ConDatosInvalidos_Devuelve400()
        {
            var idProyecto = await CrearProyectoAsync();
            var idActividad = await CrearActividadAsync(idProyecto);
            var solicitud = new { nombre = "Editada", presupuestoTotal = 10000, progresoPlaneado = 150, progresoActual = 60, costoReal = 4000 };

            var respuesta = await _cliente.PutAsJsonAsync($"{RutaProyectos}/{idProyecto}/actividades/{idActividad}", solicitud);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task PutActividad_Inexistente_Devuelve404()
        {
            var idProyecto = await CrearProyectoAsync();

            var respuesta = await _cliente.PutAsJsonAsync($"{RutaProyectos}/{idProyecto}/actividades/9999", ActividadValida);

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task DeleteActividad_Existente_Devuelve204YLuegoEs404()
        {
            var idProyecto = await CrearProyectoAsync();
            var idActividad = await CrearActividadAsync(idProyecto);
            var ruta = $"{RutaProyectos}/{idProyecto}/actividades/{idActividad}";

            var eliminada = await _cliente.DeleteAsync(ruta);
            var consultada = await _cliente.GetAsync(ruta);

            Assert.Equal(HttpStatusCode.NoContent, eliminada.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, consultada.StatusCode);
        }

        [Fact]
        public async Task DeleteActividad_Inexistente_Devuelve404()
        {
            var idProyecto = await CrearProyectoAsync();

            var respuesta = await _cliente.DeleteAsync($"{RutaProyectos}/{idProyecto}/actividades/9999");

            Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        }

        [Fact]
        public async Task Swagger_PublicaLaEspecificacionOpenApiConTodosLosEndpoints()
        {
            var respuesta = await _cliente.GetAsync("/swagger/v1/swagger.json");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var rutas = (await LeerJsonAsync(respuesta)).GetProperty("paths");
            Assert.True(rutas.TryGetProperty("/api/proyectos", out _));
            Assert.True(rutas.TryGetProperty("/api/proyectos/{id}", out _));
            Assert.True(rutas.TryGetProperty("/api/proyectos/{idProyecto}/actividades", out _));
            Assert.True(rutas.TryGetProperty("/api/proyectos/{idProyecto}/actividades/{id}", out _));
        }

        [Fact]
        public async Task SwaggerUi_EstaDisponibleEnLaRutaSwaggerUi()
        {
            var respuesta = await _cliente.GetAsync("/swagger-ui/index.html");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        }
    }
}
