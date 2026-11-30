using Microsoft.AspNetCore.Mvc;
using EVMBackend.DTOs;
using EVMBackend.Servicios;

namespace EVMBackend.Controladores
{
    /// <summary>Gestion de proyectos y sus indicadores de Valor Ganado consolidados.</summary>
    [ApiController]
    [Route("api/proyectos")]
    [Produces("application/json")]
    public class ControladorProyectos : ControllerBase
    {
        private readonly ServicioProyectos _servicio;

        public ControladorProyectos(ServicioProyectos servicio)
        {
            _servicio = servicio;
        }

        /// <summary>Lista todos los proyectos con sus actividades e indicadores EVM.</summary>
        /// <response code="200">Lista de proyectos, vacia si no existen.</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<RespuestaProyectoDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RespuestaProyectoDTO>>> ObtenerTodos()
        {
            return Ok(await _servicio.ObtenerTodosAsync());
        }

        /// <summary>Obtiene un proyecto por su identificador.</summary>
        /// <param name="id">Identificador del proyecto.</param>
        /// <response code="200">Proyecto con actividades e indicadores EVM.</response>
        /// <response code="404">El proyecto no existe.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(RespuestaProyectoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RespuestaProyectoDTO>> ObtenerPorId(int id)
        {
            var proyecto = await _servicio.ObtenerPorIdAsync(id);
            return proyecto is null ? NotFound() : Ok(proyecto);
        }

        /// <summary>Crea un proyecto.</summary>
        /// <response code="201">Proyecto creado.</response>
        /// <response code="400">Datos invalidos: nombre vacio o presupuesto no positivo.</response>
        [HttpPost]
        [ProducesResponseType(typeof(RespuestaProyectoDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RespuestaProyectoDTO>> Crear(SolicitudProyectoDTO solicitud)
        {
            var proyecto = await _servicio.CrearAsync(solicitud);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = proyecto.Id }, proyecto);
        }

        /// <summary>Reemplaza los datos de un proyecto.</summary>
        /// <param name="id">Identificador del proyecto.</param>
        /// <param name="solicitud">Datos del proyecto.</param>
        /// <response code="200">Proyecto actualizado.</response>
        /// <response code="400">Datos invalidos.</response>
        /// <response code="404">El proyecto no existe.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(RespuestaProyectoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RespuestaProyectoDTO>> Actualizar(int id, SolicitudProyectoDTO solicitud)
        {
            var proyecto = await _servicio.ActualizarAsync(id, solicitud);
            return proyecto is null ? NotFound() : Ok(proyecto);
        }

        /// <summary>Elimina un proyecto y todas sus actividades.</summary>
        /// <param name="id">Identificador del proyecto.</param>
        /// <response code="204">Proyecto eliminado.</response>
        /// <response code="404">El proyecto no existe.</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Eliminar(int id)
        {
            return await _servicio.EliminarAsync(id) ? NoContent() : NotFound();
        }
    }
}
