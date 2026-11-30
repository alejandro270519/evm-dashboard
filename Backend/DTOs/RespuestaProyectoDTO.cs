namespace EVMBackend.DTOs
{
    /// <summary>Proyecto con sus actividades y los indicadores EVM consolidados.</summary>
    public class RespuestaProyectoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal PresupuestoTotal { get; set; }
        public List<RespuestaActividadDTO> Actividades { get; set; } = new();
        public MetricasEVMDTO MetricasConsolidadas { get; set; } = new();
    }
}
