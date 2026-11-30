namespace EVMBackend.Modelos
{
    public class Actividad
    {
        public int Id { get; set; }
        public int IdProyecto { get; set; }
        public Proyecto? Proyecto { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal PresupuestoTotal { get; set; }
        public decimal ProgresoPlaneado { get; set; }
        public decimal ProgresoActual { get; set; }
        public decimal CostoReal { get; set; }
    }
}
