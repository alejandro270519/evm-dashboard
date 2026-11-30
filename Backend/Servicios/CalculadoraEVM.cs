using EVMBackend.DTOs;
using EVMBackend.Modelos;

namespace EVMBackend.Servicios
{
    public class CalculadoraEVM
    {
        public MetricasEVMDTO CalcularMetricasActividad(Actividad actividad)
        {
            var valorPlaneado = CalcularVP(actividad.ProgresoPlaneado, actividad.PresupuestoTotal);
            var valorGanado = CalcularVG(actividad.ProgresoActual, actividad.PresupuestoTotal);
            var costoReal = actividad.CostoReal;

            var varianzaCosto = CalcularVC(valorGanado, costoReal);
            var varianzaCronograma = CalcularVS(valorGanado, valorPlaneado);
            var indiceCosto = CalcularIC(valorGanado, costoReal);
            var indiceCronograma = CalcularICr(valorGanado, valorPlaneado);
            var costoEstimadoFinal = CalcularCEF(actividad.PresupuestoTotal, indiceCosto);
            var varianzaFinal = CalcularVF(actividad.PresupuestoTotal, costoEstimadoFinal);

            return new MetricasEVMDTO
            {
                ValorPlaneado = valorPlaneado,
                ValorGanado = valorGanado,
                VarianzaCosto = varianzaCosto,
                VarianzaCronograma = varianzaCronograma,
                IndiceCosto = indiceCosto,
                IndiceCronograma = indiceCronograma,
                CostoEstimadoFinal = costoEstimadoFinal,
                VarianzaFinal = varianzaFinal,
                InterpretacionCosto = InterpretarIC(indiceCosto),
                InterpretacionCronograma = InterpretarICr(indiceCronograma)
            };
        }

        public decimal CalcularVP(decimal progresoPlaneado, decimal presupuestoTotal)
        {
            return (progresoPlaneado / 100) * presupuestoTotal;
        }

        public decimal CalcularVG(decimal progresoActual, decimal presupuestoTotal)
        {
            return (progresoActual / 100) * presupuestoTotal;
        }

        public decimal CalcularVC(decimal valorGanado, decimal costoReal)
        {
            return valorGanado - costoReal;
        }

        public decimal CalcularVS(decimal valorGanado, decimal valorPlaneado)
        {
            return valorGanado - valorPlaneado;
        }

        public decimal CalcularIC(decimal valorGanado, decimal costoReal)
        {
            if (costoReal == 0) return 0;
            return valorGanado / costoReal;
        }

        public decimal CalcularICr(decimal valorGanado, decimal valorPlaneado)
        {
            if (valorPlaneado == 0) return 0;
            return valorGanado / valorPlaneado;
        }

        public decimal CalcularCEF(decimal presupuestoTotal, decimal indiceCosto)
        {
            if (indiceCosto == 0) return 0;
            return presupuestoTotal / indiceCosto;
        }

        public decimal CalcularVF(decimal presupuestoTotal, decimal costoEstimadoFinal)
        {
            return presupuestoTotal - costoEstimadoFinal;
        }

        public string InterpretarIC(decimal indiceCosto)
        {
            if (indiceCosto == 0) return "Sin datos";
            if (indiceCosto > 1) return "Bajo presupuesto";
            if (indiceCosto < 1) return "Sobre presupuesto";
            return "Dentro del presupuesto";
        }

        public string InterpretarICr(decimal indiceCronograma)
        {
            if (indiceCronograma == 0) return "Sin datos";
            if (indiceCronograma > 1) return "Adelantado";
            if (indiceCronograma < 1) return "Atrasado";
            return "A tiempo";
        }
    }
}
