namespace EVMBackend.Modelos
{
    public class Proyecto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal PresupuestoTotal { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public List<Actividad> Actividades { get; set; } = new();
    }
}
