using Microsoft.EntityFrameworkCore;
using EVMBackend.Datos;
using EVMBackend.DTOs;
using EVMBackend.Servicios;

namespace EVMBackend.Pruebas
{
    public class ServiciosPruebas
    {
        private readonly ServicioProyectos _servicioProyectos;
        private readonly ServicioActividades _servicioActividades;

        public ServiciosPruebas()
        {
            var opciones = new DbContextOptionsBuilder<ContextoBaseDatos>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            var contexto = new ContextoBaseDatos(opciones);
            var constructor = new ConstructorRespuestas(new CalculadoraEVM());

            _servicioProyectos = new ServicioProyectos(contexto, constructor);
            _servicioActividades = new ServicioActividades(contexto, constructor);
        }

        private static SolicitudProyectoDTO SolicitudProyecto(string nombre = "  Proyecto Demo  ", decimal presupuesto = 50000)
        {
            return new SolicitudProyectoDTO { Nombre = nombre, PresupuestoTotal = presupuesto };
        }

        private static SolicitudActividadDTO SolicitudActividad(string nombre = "Actividad", decimal costoReal = 5000)
        {
            return new SolicitudActividadDTO
            {
                Nombre = nombre,
                PresupuestoTotal = 10000,
                ProgresoPlaneado = 50,
                ProgresoActual = 40,
                CostoReal = costoReal
            };
        }

        [Fact]
        public async Task CrearProyecto_QuitaEspaciosDelNombreYDevuelveMetricasVacias()
        {
            var proyecto = await _servicioProyectos.CrearAsync(SolicitudProyecto());

            Assert.Equal("Proyecto Demo", proyecto.Nombre);
            Assert.Equal(50000m, proyecto.PresupuestoTotal);
            Assert.Empty(proyecto.Actividades);
            Assert.Equal("Sin actividades", proyecto.MetricasConsolidadas.InterpretacionCosto);
        }

        [Fact]
        public async Task ObtenerTodos_SinProyectos_DevuelveListaVacia()
        {
            Assert.Empty(await _servicioProyectos.ObtenerTodosAsync());
        }

        [Fact]
        public async Task ObtenerTodos_DevuelveProyectosOrdenadosConSusActividades()
        {
            var primero = await _servicioProyectos.CrearAsync(SolicitudProyecto("Primero"));
            await _servicioProyectos.CrearAsync(SolicitudProyecto("Segundo"));
            await _servicioActividades.CrearAsync(primero.Id, SolicitudActividad());

            var proyectos = await _servicioProyectos.ObtenerTodosAsync();

            Assert.Equal(new[] { "Primero", "Segundo" }, proyectos.Select(p => p.Nombre));
            Assert.Single(proyectos[0].Actividades);
            Assert.Equal(0.8m, proyectos[0].MetricasConsolidadas.IndiceCosto);
        }

        [Fact]
        public async Task ObtenerProyectoPorId_Inexistente_DevuelveNulo()
        {
            Assert.Null(await _servicioProyectos.ObtenerPorIdAsync(999));
        }

        [Fact]
        public async Task ActualizarProyecto_ReemplazaNombreYPresupuesto()
        {
            var creado = await _servicioProyectos.CrearAsync(SolicitudProyecto());

            var actualizado = await _servicioProyectos.ActualizarAsync(creado.Id, SolicitudProyecto("Renombrado", 70000));

            Assert.NotNull(actualizado);
            Assert.Equal("Renombrado", actualizado.Nombre);
            Assert.Equal(70000m, actualizado.PresupuestoTotal);
        }

        [Fact]
        public async Task ActualizarProyecto_Inexistente_DevuelveNulo()
        {
            Assert.Null(await _servicioProyectos.ActualizarAsync(999, SolicitudProyecto()));
        }

        [Fact]
        public async Task EliminarProyecto_ExistenteYLuegoInexistente_DevuelveVerdaderoYLuegoFalso()
        {
            var creado = await _servicioProyectos.CrearAsync(SolicitudProyecto());

            Assert.True(await _servicioProyectos.EliminarAsync(creado.Id));
            Assert.False(await _servicioProyectos.EliminarAsync(creado.Id));
            Assert.Null(await _servicioProyectos.ObtenerPorIdAsync(creado.Id));
        }

        [Fact]
        public async Task CrearActividad_EnProyectoExistente_CalculaSusMetricas()
        {
            var proyecto = await _servicioProyectos.CrearAsync(SolicitudProyecto());

            var actividad = await _servicioActividades.CrearAsync(proyecto.Id, SolicitudActividad());

            Assert.NotNull(actividad);
            Assert.Equal(4000m, actividad.Metricas.ValorGanado);
            Assert.Equal(12500m, actividad.Metricas.CostoEstimadoFinal);
        }

        [Fact]
        public async Task CrearActividad_EnProyectoInexistente_DevuelveNulo()
        {
            Assert.Null(await _servicioActividades.CrearAsync(999, SolicitudActividad()));
        }

        [Fact]
        public async Task ObtenerActividadesPorProyecto_ProyectoInexistente_DevuelveNulo()
        {
            Assert.Null(await _servicioActividades.ObtenerPorProyectoAsync(999));
        }

        [Fact]
        public async Task ObtenerActividadesPorProyecto_SoloDevuelveLasDelProyectoIndicado()
        {
            var proyectoA = await _servicioProyectos.CrearAsync(SolicitudProyecto("A"));
            var proyectoB = await _servicioProyectos.CrearAsync(SolicitudProyecto("B"));
            await _servicioActividades.CrearAsync(proyectoA.Id, SolicitudActividad("De A"));
            await _servicioActividades.CrearAsync(proyectoB.Id, SolicitudActividad("De B"));

            var actividades = await _servicioActividades.ObtenerPorProyectoAsync(proyectoA.Id);

            Assert.NotNull(actividades);
            Assert.Equal("De A", Assert.Single(actividades).Nombre);
        }

        [Fact]
        public async Task ObtenerActividadPorId_DeOtroProyecto_DevuelveNulo()
        {
            var proyectoA = await _servicioProyectos.CrearAsync(SolicitudProyecto("A"));
            var proyectoB = await _servicioProyectos.CrearAsync(SolicitudProyecto("B"));
            var actividad = await _servicioActividades.CrearAsync(proyectoA.Id, SolicitudActividad());

            Assert.Null(await _servicioActividades.ObtenerPorIdAsync(proyectoB.Id, actividad!.Id));
            Assert.NotNull(await _servicioActividades.ObtenerPorIdAsync(proyectoA.Id, actividad.Id));
        }

        [Fact]
        public async Task ActualizarActividad_RecalculaLasMetricas()
        {
            var proyecto = await _servicioProyectos.CrearAsync(SolicitudProyecto());
            var actividad = await _servicioActividades.CrearAsync(proyecto.Id, SolicitudActividad());

            var actualizada = await _servicioActividades.ActualizarAsync(proyecto.Id, actividad!.Id, SolicitudActividad("Nueva", costoReal: 0));

            Assert.NotNull(actualizada);
            Assert.Equal("Nueva", actualizada.Nombre);
            Assert.Null(actualizada.Metricas.IndiceCosto);
            Assert.Equal("Sin datos", actualizada.Metricas.InterpretacionCosto);
        }

        [Fact]
        public async Task ActualizarActividad_Inexistente_DevuelveNulo()
        {
            var proyecto = await _servicioProyectos.CrearAsync(SolicitudProyecto());

            Assert.Null(await _servicioActividades.ActualizarAsync(proyecto.Id, 999, SolicitudActividad()));
        }

        [Fact]
        public async Task EliminarActividad_ExistenteYLuegoInexistente_DevuelveVerdaderoYLuegoFalso()
        {
            var proyecto = await _servicioProyectos.CrearAsync(SolicitudProyecto());
            var actividad = await _servicioActividades.CrearAsync(proyecto.Id, SolicitudActividad());

            Assert.True(await _servicioActividades.EliminarAsync(proyecto.Id, actividad!.Id));
            Assert.False(await _servicioActividades.EliminarAsync(proyecto.Id, actividad.Id));
        }
    }
}
