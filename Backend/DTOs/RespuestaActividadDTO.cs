namespace EVMBackend.DTOs
{
    /// <summary>Actividad con sus indicadores EVM calculados.</summary>
    public class RespuestaActividadDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal PresupuestoTotal { get; set; }
        public decimal ProgresoPlaneado { get; set; }
        public decimal ProgresoActual { get; set; }
        public decimal CostoReal { get; set; }
        public MetricasEVMDTO Metricas { get; set; } = new();
    }
}
