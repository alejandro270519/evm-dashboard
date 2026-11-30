using EVMBackend.DTOs;
using EVMBackend.Modelos;

namespace EVMBackend.Servicios
{
    public class ConstructorRespuestas
    {
        private readonly CalculadoraEVM _calculadora;

        public ConstructorRespuestas(CalculadoraEVM calculadora)
        {
            _calculadora = calculadora;
        }

        public RespuestaActividadDTO Construir(Actividad actividad)
        {
            return new RespuestaActividadDTO
            {
                Id = actividad.Id,
                Nombre = actividad.Nombre,
                PresupuestoTotal = actividad.PresupuestoTotal,
                ProgresoPlaneado = actividad.ProgresoPlaneado,
                ProgresoActual = actividad.ProgresoActual,
                CostoReal = actividad.CostoReal,
                Metricas = _calculadora.CalcularMetricasActividad(actividad)
            };
        }

        public RespuestaProyectoDTO Construir(Proyecto proyecto)
        {
            return new RespuestaProyectoDTO
            {
                Id = proyecto.Id,
                Nombre = proyecto.Nombre,
                PresupuestoTotal = proyecto.PresupuestoTotal,
                Actividades = proyecto.Actividades.Select(Construir).ToList(),
                MetricasConsolidadas = _calculadora.CalcularMetricasConsolidadas(proyecto.Actividades)
            };
        }
    }
}
