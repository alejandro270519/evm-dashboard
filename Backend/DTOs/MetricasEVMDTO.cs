namespace EVMBackend.DTOs
{
    /// <summary>Indicadores de Valor Ganado de una actividad o de un proyecto consolidado.</summary>
    public class MetricasEVMDTO
    {
        /// <summary>BAC: presupuesto total planificado.</summary>
        public decimal PresupuestoTotal { get; set; }

        /// <summary>PV: valor planificado (porcentaje planificado por BAC).</summary>
        public decimal ValorPlaneado { get; set; }

        /// <summary>EV: valor ganado (porcentaje completado por BAC).</summary>
        public decimal ValorGanado { get; set; }

        /// <summary>AC: costo real incurrido.</summary>
        public decimal CostoReal { get; set; }

        /// <summary>CV: varianza de costo (EV - AC).</summary>
        public decimal VarianzaCosto { get; set; }

        /// <summary>SV: varianza de cronograma (EV - PV).</summary>
        public decimal VarianzaCronograma { get; set; }

        /// <summary>CPI: indice de desempeno de costo (EV / AC). Nulo si AC es cero.</summary>
        public decimal? IndiceCosto { get; set; }

        /// <summary>SPI: indice de desempeno de cronograma (EV / PV). Nulo si PV es cero.</summary>
        public decimal? IndiceCronograma { get; set; }

        /// <summary>EAC: estimado al completar (BAC / CPI). Nulo si CPI no esta definido o es cero.</summary>
        public decimal? CostoEstimadoFinal { get; set; }

        /// <summary>VAC: varianza al completar (BAC - EAC). Nulo si EAC no esta definido.</summary>
        public decimal? VarianzaFinal { get; set; }

        /// <summary>Interpretacion del CPI: bajo, sobre o en presupuesto.</summary>
        public string InterpretacionCosto { get; set; } = string.Empty;

        /// <summary>Interpretacion del SPI: adelantado, atrasado o en cronograma.</summary>
        public string InterpretacionCronograma { get; set; } = string.Empty;
    }
}
