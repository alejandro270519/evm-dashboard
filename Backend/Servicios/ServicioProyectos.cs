using Microsoft.EntityFrameworkCore;
using EVMBackend.Datos;
using EVMBackend.DTOs;
using EVMBackend.Modelos;

namespace EVMBackend.Servicios
{
    public class ServicioProyectos
    {
        private readonly ContextoBaseDatos _contexto;
        private readonly ConstructorRespuestas _constructor;

        public ServicioProyectos(ContextoBaseDatos contexto, ConstructorRespuestas constructor)
        {
            _contexto = contexto;
            _constructor = constructor;
        }

        public async Task<List<RespuestaProyectoDTO>> ObtenerTodosAsync()
        {
            var proyectos = await _contexto.Proyectos
                .Include(p => p.Actividades)
                .OrderBy(p => p.Id)
                .ToListAsync();

            return proyectos.Select(_constructor.Construir).ToList();
        }

        public async Task<RespuestaProyectoDTO?> ObtenerPorIdAsync(int id)
        {
            var proyecto = await BuscarConActividadesAsync(id);
            return proyecto is null ? null : _constructor.Construir(proyecto);
        }

        public async Task<RespuestaProyectoDTO> CrearAsync(SolicitudProyectoDTO solicitud)
        {
            var proyecto = new Proyecto
            {
                Nombre = solicitud.Nombre.Trim(),
                PresupuestoTotal = solicitud.PresupuestoTotal
            };

            _contexto.Proyectos.Add(proyecto);
            await _contexto.SaveChangesAsync();

            return _constructor.Construir(proyecto);
        }

        public async Task<RespuestaProyectoDTO?> ActualizarAsync(int id, SolicitudProyectoDTO solicitud)
        {
            var proyecto = await BuscarConActividadesAsync(id);
            if (proyecto is null) return null;

            proyecto.Nombre = solicitud.Nombre.Trim();
            proyecto.PresupuestoTotal = solicitud.PresupuestoTotal;
            await _contexto.SaveChangesAsync();

            return _constructor.Construir(proyecto);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var proyecto = await _contexto.Proyectos.FindAsync(id);
            if (proyecto is null) return false;

            _contexto.Proyectos.Remove(proyecto);
            await _contexto.SaveChangesAsync();
            return true;
        }

        private Task<Proyecto?> BuscarConActividadesAsync(int id)
        {
            return _contexto.Proyectos
                .Include(p => p.Actividades)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
