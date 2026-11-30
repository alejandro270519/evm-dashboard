using Microsoft.AspNetCore.Mvc;
using EVMBackend.DTOs;
using EVMBackend.Servicios;

namespace EVMBackend.Controladores
{
    /// <summary>Gestion de las actividades de un proyecto y sus indicadores de Valor Ganado.</summary>
    [ApiController]
    [Route("api/proyectos/{idProyecto:int}/actividades")]
    [Produces("application/json")]
    public class ControladorActividades : ControllerBase
    {
        private readonly ServicioActividades _servicio;

        public ControladorActividades(ServicioActividades servicio)
        {
            _servicio = servicio;
        }

        /// <summary>Lista las actividades de un proyecto con sus indicadores EVM.</summary>
        /// <param name="idProyecto">Identificador del proyecto.</param>
        /// <response code="200">Lista de actividades, vacia si no tiene.</response>
        /// <response code="404">El proyecto no existe.</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<RespuestaActividadDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<RespuestaActividadDTO>>> ObtenerPorProyecto(int idProyecto)
        {
            var actividades = await _servicio.ObtenerPorProyectoAsync(idProyecto);
            return actividades is null ? NotFound() : Ok(actividades);
        }

        /// <summary>Obtiene una actividad por su identificador.</summary>
        /// <param name="idProyecto">Identificador del proyecto.</param>
        /// <param name="id">Identificador de la actividad.</param>
        /// <response code="200">Actividad con sus indicadores EVM.</response>
        /// <response code="404">La actividad no existe en el proyecto.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(RespuestaActividadDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RespuestaActividadDTO>> ObtenerPorId(int idProyecto, int id)
        {
            var actividad = await _servicio.ObtenerPorIdAsync(idProyecto, id);
            return actividad is null ? NotFound() : Ok(actividad);
        }

        /// <summary>Crea una actividad dentro de un proyecto.</summary>
        /// <param name="idProyecto">Identificador del proyecto.</param>
        /// <param name="solicitud">Datos de la actividad.</param>
        /// <response code="201">Actividad creada con sus indicadores EVM.</response>
        /// <response code="400">Datos invalidos: porcentajes fuera de 0 a 100, presupuesto no positivo o costo negativo.</response>
        /// <response code="404">El proyecto no existe.</response>
        [HttpPost]
        [ProducesResponseType(typeof(RespuestaActividadDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RespuestaActividadDTO>> Crear(int idProyecto, SolicitudActividadDTO solicitud)
        {
            var actividad = await _servicio.CrearAsync(idProyecto, solicitud);
            if (actividad is null) return NotFound();

            return CreatedAtAction(nameof(ObtenerPorId), new { idProyecto, id = actividad.Id }, actividad);
        }

        /// <summary>Reemplaza los datos de una actividad.</summary>
        /// <param name="idProyecto">Identificador del proyecto.</param>
        /// <param name="id">Identificador de la actividad.</param>
        /// <param name="solicitud">Datos de la actividad.</param>
        /// <response code="200">Actividad actualizada con sus indicadores EVM.</response>
        /// <response code="400">Datos invalidos.</response>
        /// <response code="404">La actividad no existe en el proyecto.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(RespuestaActividadDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RespuestaActividadDTO>> Actualizar(int idProyecto, int id, SolicitudActividadDTO solicitud)
        {
            var actividad = await _servicio.ActualizarAsync(idProyecto, id, solicitud);
            return actividad is null ? NotFound() : Ok(actividad);
        }

        /// <summary>Elimina una actividad.</summary>
        /// <param name="idProyecto">Identificador del proyecto.</param>
        /// <param name="id">Identificador de la actividad.</param>
        /// <response code="204">Actividad eliminada.</response>
        /// <response code="404">La actividad no existe en el proyecto.</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Eliminar(int idProyecto, int id)
        {
            return await _servicio.EliminarAsync(idProyecto, id) ? NoContent() : NotFound();
        }
    }
}
