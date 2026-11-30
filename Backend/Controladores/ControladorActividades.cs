using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EVMBackend.Datos;
using EVMBackend.Modelos;
using EVMBackend.DTOs;
using EVMBackend.Servicios;

namespace EVMBackend.Controladores
{
    [ApiController]
    [Route("api/proyectos/{idProyecto}/actividades")]
    public class ControladorActividades : ControllerBase
    {
        private readonly ContextoBaseDatos _contexto;
        private readonly CalculadoraEVM _calculadora;

        public ControladorActividades(ContextoBaseDatos contexto, CalculadoraEVM calculadora)
        {
            _contexto = contexto;
            _calculadora = calculadora;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<RespuestaActividadDTO>>> ObtenerPorProyecto(int idProyecto)
        {
            var proyecto = await _contexto.Proyectos.FindAsync(idProyecto);
            if (proyecto == null)
                return NotFound(new { mensaje = "Proyecto no encontrado" });

            var actividades = await _contexto.Actividades
                .Where(a => a.IdProyecto == idProyecto)
                .ToListAsync();

            var resultado = actividades.Select(a => MapearActividadDTO(a)).ToList();
            return Ok(resultado);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RespuestaActividadDTO>> ObtenerPorId(int idProyecto, int id)
        {
            var actividad = await _contexto.Actividades
                .FirstOrDefaultAsync(a => a.Id == id && a.IdProyecto == idProyecto);

            if (actividad == null)
                return NotFound(new { mensaje = "Actividad no encontrada" });

            return Ok(MapearActividadDTO(actividad));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RespuestaActividadDTO>> Crear(int idProyecto, [FromBody] CrearActividadDTO dto)
        {
            var proyecto = await _contexto.Proyectos.FindAsync(idProyecto);
            if (proyecto == null)
                return NotFound(new { mensaje = "Proyecto no encontrado" });

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return BadRequest(new { mensaje = "El nombre de la actividad es requerido" });

            if (dto.PresupuestoTotal <= 0)
                return BadRequest(new { mensaje = "El presupuesto debe ser mayor a 0" });

            if (dto.ProgresoPlaneado < 0 || dto.ProgresoPlaneado > 100)
                return BadRequest(new { mensaje = "El progreso planeado debe estar entre 0 y 100" });

            if (dto.ProgresoActual < 0 || dto.ProgresoActual > 100)
                return BadRequest(new { mensaje = "El progreso actual debe estar entre 0 y 100" });

            if (dto.CostoReal < 0)
                return BadRequest(new { mensaje = "El costo real no puede ser negativo" });

            var actividad = new Actividad
            {
                IdProyecto = idProyecto,
                Nombre = dto.Nombre,
                PresupuestoTotal = dto.PresupuestoTotal,
                ProgresoPlaneado = dto.ProgresoPlaneado,
                ProgresoActual = dto.ProgresoActual,
                CostoReal = dto.CostoReal
            };

            _contexto.Actividades.Add(actividad);
            await _contexto.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerPorId), new { idProyecto, id = actividad.Id }, MapearActividadDTO(actividad));
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RespuestaActividadDTO>> Actualizar(int idProyecto, int id, [FromBody] ActualizarActividadDTO dto)
        {
            var actividad = await _contexto.Actividades
                .FirstOrDefaultAsync(a => a.Id == id && a.IdProyecto == idProyecto);

            if (actividad == null)
                return NotFound(new { mensaje = "Actividad no encontrada" });

            if (!string.IsNullOrWhiteSpace(dto.Nombre))
                actividad.Nombre = dto.Nombre;

            if (dto.PresupuestoTotal.HasValue && dto.PresupuestoTotal > 0)
                actividad.PresupuestoTotal = dto.PresupuestoTotal.Value;

            if (dto.ProgresoPlaneado.HasValue)
                actividad.ProgresoPlaneado = dto.ProgresoPlaneado.Value;

            if (dto.ProgresoActual.HasValue)
                actividad.ProgresoActual = dto.ProgresoActual.Value;

            if (dto.CostoReal.HasValue)
                actividad.CostoReal = dto.CostoReal.Value;

            await _contexto.SaveChangesAsync();

            return Ok(MapearActividadDTO(actividad));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Eliminar(int idProyecto, int id)
        {
            var actividad = await _contexto.Actividades
                .FirstOrDefaultAsync(a => a.Id == id && a.IdProyecto == idProyecto);

            if (actividad == null)
                return NotFound(new { mensaje = "Actividad no encontrada" });

            _contexto.Actividades.Remove(actividad);
            await _contexto.SaveChangesAsync();

            return NoContent();
        }

        private RespuestaActividadDTO MapearActividadDTO(Actividad actividad)
        {
            return new RespuestaActividadDTO
            {
                Id = actividad.Id,
                Nombre = actividad.Nombre,
                PresupuestoTotal = actividad.PresupuestoTotal,
                ProgresoPlaneado = actividad.ProgresoPlaneado,
                ProgresoActual = actividad.ProgresoActual,
                CostoReal = actividad.CostoReal,
                Metricas = _calculadora.CalcularMetricasActividad(actividad)
            };
        }
    }

    public class CrearActividadDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal PresupuestoTotal { get; set; }
        public decimal ProgresoPlaneado { get; set; }
        public decimal ProgresoActual { get; set; }
        public decimal CostoReal { get; set; }
    }

    public class ActualizarActividadDTO
    {
        public string? Nombre { get; set; }
        public decimal? PresupuestoTotal { get; set; }
        public decimal? ProgresoPlaneado { get; set; }
        public decimal? ProgresoActual { get; set; }
        public decimal? CostoReal { get; set; }
    }
}
