using System.ComponentModel.DataAnnotations;
using EVMBackend.Constantes;

namespace EVMBackend.DTOs
{
    /// <summary>Datos para crear o reemplazar un proyecto.</summary>
    public class SolicitudProyectoDTO
    {
        [Required(AllowEmptyStrings = false)]
        [StringLength(ConstantesValidacion.LongitudMaximaNombre)]
        public string Nombre { get; set; } = string.Empty;

        [Range(ConstantesValidacion.MontoMinimoPositivo, ConstantesValidacion.MontoMaximo)]
        public decimal PresupuestoTotal { get; set; }
    }
}
