using System.ComponentModel.DataAnnotations;
using EVMBackend.Constantes;

namespace EVMBackend.DTOs
{
    /// <summary>Datos para crear o reemplazar una actividad.</summary>
    public class SolicitudActividadDTO
    {
        [Required(AllowEmptyStrings = false)]
        [StringLength(ConstantesValidacion.LongitudMaximaNombre)]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>BAC: presupuesto total planificado.</summary>
        [Range(ConstantesValidacion.MontoMinimoPositivo, ConstantesValidacion.MontoMaximo)]
        public decimal PresupuestoTotal { get; set; }

        /// <summary>Porcentaje de avance planificado a la fecha de corte (0 a 100).</summary>
        [Range(ConstantesValidacion.PorcentajeMinimo, ConstantesValidacion.PorcentajeMaximo)]
        public decimal ProgresoPlaneado { get; set; }

        /// <summary>Porcentaje de avance real completado (0 a 100).</summary>
        [Range(ConstantesValidacion.PorcentajeMinimo, ConstantesValidacion.PorcentajeMaximo)]
        public decimal ProgresoActual { get; set; }

        /// <summary>AC: costo real incurrido hasta la fecha.</summary>
        [Range(0, ConstantesValidacion.MontoMaximo)]
        public decimal CostoReal { get; set; }
    }
}
