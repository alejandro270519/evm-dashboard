using EVMBackend.Constantes;
using EVMBackend.DTOs;
using EVMBackend.Modelos;

namespace EVMBackend.Servicios
{
    public class CalculadoraEVM
    {
        public MetricasEVMDTO CalcularMetricasActividad(Actividad actividad)
        {
            var valorPlaneado = CalcularValorDesdePorcentaje(actividad.ProgresoPlaneado, actividad.PresupuestoTotal);
            var valorGanado = CalcularValorDesdePorcentaje(actividad.ProgresoActual, actividad.PresupuestoTotal);

            return CalcularMetricas(actividad.PresupuestoTotal, valorPlaneado, valorGanado, actividad.CostoReal);
        }

        public MetricasEVMDTO CalcularMetricasConsolidadas(IReadOnlyCollection<Actividad> actividades)
        {
            if (actividades.Count == 0)
            {
                return new MetricasEVMDTO
                {
                    InterpretacionCosto = TextosInterpretacion.SinActividades,
                    InterpretacionCronograma = TextosInterpretacion.SinActividades
                };
            }

            var presupuestoTotal = actividades.Sum(a => a.PresupuestoTotal);
            var valorPlaneado = actividades.Sum(a => CalcularValorDesdePorcentaje(a.ProgresoPlaneado, a.PresupuestoTotal));
            var valorGanado = actividades.Sum(a => CalcularValorDesdePorcentaje(a.ProgresoActual, a.PresupuestoTotal));
            var costoReal = actividades.Sum(a => a.CostoReal);

            return CalcularMetricas(presupuestoTotal, valorPlaneado, valorGanado, costoReal);
        }

        public MetricasEVMDTO CalcularMetricas(decimal presupuestoTotal, decimal valorPlaneado, decimal valorGanado, decimal costoReal)
        {
            var indiceCosto = Dividir(valorGanado, costoReal);
            var indiceCronograma = Dividir(valorGanado, valorPlaneado);
            var costoEstimadoFinal = CalcularCostoEstimadoFinal(presupuestoTotal, indiceCosto);

            return new MetricasEVMDTO
            {
                PresupuestoTotal = presupuestoTotal,
                ValorPlaneado = Redondear(valorPlaneado, ConstantesEVM.DecimalesMonto),
                ValorGanado = Redondear(valorGanado, ConstantesEVM.DecimalesMonto),
                CostoReal = Redondear(costoReal, ConstantesEVM.DecimalesMonto),
                VarianzaCosto = Redondear(valorGanado - costoReal, ConstantesEVM.DecimalesMonto),
                VarianzaCronograma = Redondear(valorGanado - valorPlaneado, ConstantesEVM.DecimalesMonto),
                IndiceCosto = Redondear(indiceCosto, ConstantesEVM.DecimalesIndice),
                IndiceCronograma = Redondear(indiceCronograma, ConstantesEVM.DecimalesIndice),
                CostoEstimadoFinal = Redondear(costoEstimadoFinal, ConstantesEVM.DecimalesMonto),
                VarianzaFinal = Redondear(presupuestoTotal - costoEstimadoFinal, ConstantesEVM.DecimalesMonto),
                InterpretacionCosto = InterpretarCosto(indiceCosto),
                InterpretacionCronograma = InterpretarCronograma(indiceCronograma)
            };
        }

        public decimal CalcularValorDesdePorcentaje(decimal porcentaje, decimal presupuestoTotal)
        {
            return porcentaje / ConstantesEVM.EscalaPorcentaje * presupuestoTotal;
        }

        public decimal? CalcularCostoEstimadoFinal(decimal presupuestoTotal, decimal? indiceCosto)
        {
            return indiceCosto > 0 ? presupuestoTotal / indiceCosto : null;
        }

        public string InterpretarCosto(decimal? indiceCosto)
        {
            return Interpretar(
                indiceCosto,
                TextosInterpretacion.BajoPresupuesto,
                TextosInterpretacion.SobrePresupuesto,
                TextosInterpretacion.EnPresupuesto);
        }

        public string InterpretarCronograma(decimal? indiceCronograma)
        {
            return Interpretar(
                indiceCronograma,
                TextosInterpretacion.Adelantado,
                TextosInterpretacion.Atrasado,
                TextosInterpretacion.EnCronograma);
        }

        private static string Interpretar(decimal? indice, string textoMayor, string textoMenor, string textoIgual)
        {
            if (indice is null) return TextosInterpretacion.SinDatos;
            if (indice > ConstantesEVM.IndiceReferencia) return textoMayor;
            if (indice < ConstantesEVM.IndiceReferencia) return textoMenor;
            return textoIgual;
        }

        private static decimal? Dividir(decimal numerador, decimal denominador)
        {
            return denominador == 0 ? null : numerador / denominador;
        }

        private static decimal? Redondear(decimal? valor, int decimales)
        {
            return valor.HasValue ? Math.Round(valor.Value, decimales) : null;
        }

        private static decimal Redondear(decimal valor, int decimales)
        {
            return Math.Round(valor, decimales);
        }
    }
}
