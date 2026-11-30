namespace EVMBackend.DTOs
{
    public class MetricasEVMDTO
    {
        public decimal ValorPlaneado { get; set; }
        public decimal ValorGanado { get; set; }
        public decimal VarianzaCosto { get; set; }
        public decimal VarianzaCronograma { get; set; }
        public decimal IndiceCosto { get; set; }
        public decimal IndiceCronograma { get; set; }
        public decimal CostoEstimadoFinal { get; set; }
        public decimal VarianzaFinal { get; set; }
        public string InterpretacionCosto { get; set; } = string.Empty;
        public string InterpretacionCronograma { get; set; } = string.Empty;
    }
}
