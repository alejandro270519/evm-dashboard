using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EVMBackend.Datos;
using EVMBackend.Modelos;
using EVMBackend.DTOs;
using EVMBackend.Servicios;

namespace EVMBackend.Controladores
{
    [ApiController]
    [Route("api/proyectos")]
    public class ControladorProyectos : ControllerBase
    {
        private readonly ContextoBaseDatos _contexto;
        private readonly CalculadoraEVM _calculadora;
        private readonly ServicioProyectoEVM _servicioProyecto;

        public ControladorProyectos(ContextoBaseDatos contexto, CalculadoraEVM calculadora, ServicioProyectoEVM servicioProyecto)
        {
            _contexto = contexto;
            _calculadora = calculadora;
            _servicioProyecto = servicioProyecto;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RespuestaProyectoDTO>>> ObtenerTodos()
        {
            var proyectos = await _contexto.Proyectos
                .Include(p => p.Actividades)
                .ToListAsync();

            var resultado = proyectos.Select(p => MapearProyectoDTO(p)).ToList();
            return Ok(resultado);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RespuestaProyectoDTO>> ObtenerPorId(int id)
        {
            var proyecto = await _contexto.Proyectos
                .Include(p => p.Actividades)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proyecto == null)
                return NotFound(new { mensaje = "Proyecto no encontrado" });

            return Ok(MapearProyectoDTO(proyecto));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RespuestaProyectoDTO>> Crear([FromBody] CrearProyectoDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return BadRequest(new { mensaje = "El nombre del proyecto es requerido" });

            if (dto.PresupuestoTotal <= 0)
                return BadRequest(new { mensaje = "El presupuesto debe ser mayor a 0" });

            var proyecto = new Proyecto
            {
                Nombre = dto.Nombre,
                PresupuestoTotal = dto.PresupuestoTotal
            };

            _contexto.Proyectos.Add(proyecto);
            await _contexto.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerPorId), new { id = proyecto.Id }, MapearProyectoDTO(proyecto));
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RespuestaProyectoDTO>> Actualizar(int id, [FromBody] ActualizarProyectoDTO dto)
        {
            var proyecto = await _contexto.Proyectos.FindAsync(id);
            if (proyecto == null)
                return NotFound(new { mensaje = "Proyecto no encontrado" });

            if (!string.IsNullOrWhiteSpace(dto.Nombre))
                proyecto.Nombre = dto.Nombre;

            if (dto.PresupuestoTotal.HasValue && dto.PresupuestoTotal > 0)
                proyecto.PresupuestoTotal = dto.PresupuestoTotal.Value;

            await _contexto.SaveChangesAsync();
            await _contexto.Entry(proyecto).ReloadAsync();
            await _contexto.Entry(proyecto).Collection(p => p.Actividades).LoadAsync();

            return Ok(MapearProyectoDTO(proyecto));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Eliminar(int id)
        {
            var proyecto = await _contexto.Proyectos.FindAsync(id);
            if (proyecto == null)
                return NotFound(new { mensaje = "Proyecto no encontrado" });

            _contexto.Proyectos.Remove(proyecto);
            await _contexto.SaveChangesAsync();

            return NoContent();
        }

        private RespuestaProyectoDTO MapearProyectoDTO(Proyecto proyecto)
        {
            var actividades = proyecto.Actividades.Select(a => new RespuestaActividadDTO
            {
                Id = a.Id,
                Nombre = a.Nombre,
                PresupuestoTotal = a.PresupuestoTotal,
                ProgresoPlaneado = a.ProgresoPlaneado,
                ProgresoActual = a.ProgresoActual,
                CostoReal = a.CostoReal,
                Metricas = _calculadora.CalcularMetricasActividad(a)
            }).ToList();

            var metricasConsolidadas = _servicioProyecto.ConsolidarMetricasActividades(proyecto.Actividades);

            return new RespuestaProyectoDTO
            {
                Id = proyecto.Id,
                Nombre = proyecto.Nombre,
                Actividades = actividades,
                MetricasConsolidadas = metricasConsolidadas
            };
        }
    }

    public class CrearProyectoDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal PresupuestoTotal { get; set; }
    }

    public class ActualizarProyectoDTO
    {
        public string? Nombre { get; set; }
        public decimal? PresupuestoTotal { get; set; }
    }
}
