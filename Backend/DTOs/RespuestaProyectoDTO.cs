namespace EVMBackend.DTOs
{
    public class RespuestaProyectoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public List<RespuestaActividadDTO> Actividades { get; set; } = new();
        public MetricasEVMDTO MetricasConsolidadas { get; set; } = new();
    }
}
