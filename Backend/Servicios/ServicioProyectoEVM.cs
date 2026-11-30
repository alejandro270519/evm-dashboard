using EVMBackend.DTOs;
using EVMBackend.Modelos;

namespace EVMBackend.Servicios
{
    public class ServicioProyectoEVM
    {
        private readonly CalculadoraEVM _calculadora;

        public ServicioProyectoEVM(CalculadoraEVM calculadora)
        {
            _calculadora = calculadora;
        }

        public MetricasEVMDTO ConsolidarMetricasActividades(List<Actividad> actividades)
        {
            if (actividades == null || actividades.Count == 0)
            {
                return new MetricasEVMDTO
                {
                    InterpretacionCosto = "Sin actividades",
                    InterpretacionCronograma = "Sin actividades"
                };
            }

            var totalVP = SumarTodosVP(actividades);
            var totalVG = SumarTodosVG(actividades);
            var totalCR = SumarTodosCR(actividades);
            var totalPresupuesto = actividades.Sum(a => a.PresupuestoTotal);

            var varianzaCosto = totalVG - totalCR;
            var varianzaCronograma = totalVG - totalVP;
            var indiceCosto = _calculadora.CalcularIC(totalVG, totalCR);
            var indiceCronograma = _calculadora.CalcularICr(totalVG, totalVP);
            var costoEstimadoFinal = _calculadora.CalcularCEF(totalPresupuesto, indiceCosto);
            var varianzaFinal = _calculadora.CalcularVF(totalPresupuesto, costoEstimadoFinal);

            return new MetricasEVMDTO
            {
                ValorPlaneado = totalVP,
                ValorGanado = totalVG,
                VarianzaCosto = varianzaCosto,
                VarianzaCronograma = varianzaCronograma,
                IndiceCosto = indiceCosto,
                IndiceCronograma = indiceCronograma,
                CostoEstimadoFinal = costoEstimadoFinal,
                VarianzaFinal = varianzaFinal,
                InterpretacionCosto = _calculadora.InterpretarIC(indiceCosto),
                InterpretacionCronograma = _calculadora.InterpretarICr(indiceCronograma)
            };
        }

        public decimal SumarTodosVP(List<Actividad> actividades)
        {
            return actividades.Sum(a => _calculadora.CalcularVP(a.ProgresoPlaneado, a.PresupuestoTotal));
        }

        public decimal SumarTodosVG(List<Actividad> actividades)
        {
            return actividades.Sum(a => _calculadora.CalcularVG(a.ProgresoActual, a.PresupuestoTotal));
        }

        public decimal SumarTodosCR(List<Actividad> actividades)
        {
            return actividades.Sum(a => a.CostoReal);
        }
    }
}
