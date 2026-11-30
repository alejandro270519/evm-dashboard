using Microsoft.EntityFrameworkCore;
using EVMBackend.Datos;
using EVMBackend.DTOs;
using EVMBackend.Modelos;

namespace EVMBackend.Servicios
{
    public class ServicioActividades
    {
        private readonly ContextoBaseDatos _contexto;
        private readonly ConstructorRespuestas _constructor;

        public ServicioActividades(ContextoBaseDatos contexto, ConstructorRespuestas constructor)
        {
            _contexto = contexto;
            _constructor = constructor;
        }

        public async Task<List<RespuestaActividadDTO>?> ObtenerPorProyectoAsync(int idProyecto)
        {
            if (!await ExisteProyectoAsync(idProyecto)) return null;

            var actividades = await _contexto.Actividades
                .Where(a => a.IdProyecto == idProyecto)
                .OrderBy(a => a.Id)
                .ToListAsync();

            return actividades.Select(_constructor.Construir).ToList();
        }

        public async Task<RespuestaActividadDTO?> ObtenerPorIdAsync(int idProyecto, int id)
        {
            var actividad = await BuscarAsync(idProyecto, id);
            return actividad is null ? null : _constructor.Construir(actividad);
        }

        public async Task<RespuestaActividadDTO?> CrearAsync(int idProyecto, SolicitudActividadDTO solicitud)
        {
            if (!await ExisteProyectoAsync(idProyecto)) return null;

            var actividad = new Actividad { IdProyecto = idProyecto };
            AplicarSolicitud(actividad, solicitud);

            _contexto.Actividades.Add(actividad);
            await _contexto.SaveChangesAsync();

            return _constructor.Construir(actividad);
        }

        public async Task<RespuestaActividadDTO?> ActualizarAsync(int idProyecto, int id, SolicitudActividadDTO solicitud)
        {
            var actividad = await BuscarAsync(idProyecto, id);
            if (actividad is null) return null;

            AplicarSolicitud(actividad, solicitud);
            await _contexto.SaveChangesAsync();

            return _constructor.Construir(actividad);
        }

        public async Task<bool> EliminarAsync(int idProyecto, int id)
        {
            var actividad = await BuscarAsync(idProyecto, id);
            if (actividad is null) return false;

            _contexto.Actividades.Remove(actividad);
            await _contexto.SaveChangesAsync();
            return true;
        }

        private static void AplicarSolicitud(Actividad actividad, SolicitudActividadDTO solicitud)
        {
            actividad.Nombre = solicitud.Nombre.Trim();
            actividad.PresupuestoTotal = solicitud.PresupuestoTotal;
            actividad.ProgresoPlaneado = solicitud.ProgresoPlaneado;
            actividad.ProgresoActual = solicitud.ProgresoActual;
            actividad.CostoReal = solicitud.CostoReal;
        }

        private Task<bool> ExisteProyectoAsync(int idProyecto)
        {
            return _contexto.Proyectos.AnyAsync(p => p.Id == idProyecto);
        }

        private Task<Actividad?> BuscarAsync(int idProyecto, int id)
        {
            return _contexto.Actividades
                .FirstOrDefaultAsync(a => a.Id == id && a.IdProyecto == idProyecto);
        }
    }
}
