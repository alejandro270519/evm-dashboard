import axios, { isAxiosError } from 'axios'
import type { Proyecto, Actividad, SolicitudProyecto, SolicitudActividad } from '../Types/tipos'

const cliente = axios.create({ baseURL: import.meta.env.VITE_API_URL ?? '/api' })

const RUTA_PROYECTOS = '/proyectos'

const rutaActividades = (idProyecto: number) => `${RUTA_PROYECTOS}/${idProyecto}/actividades`

export const servicioProyecto = {
  async obtenerProyectos(): Promise<Proyecto[]> {
    return (await cliente.get<Proyecto[]>(RUTA_PROYECTOS)).data
  },

  async obtenerProyecto(id: number): Promise<Proyecto> {
    return (await cliente.get<Proyecto>(`${RUTA_PROYECTOS}/${id}`)).data
  },

  async crearProyecto(solicitud: SolicitudProyecto): Promise<Proyecto> {
    return (await cliente.post<Proyecto>(RUTA_PROYECTOS, solicitud)).data
  },

  async actualizarProyecto(id: number, solicitud: SolicitudProyecto): Promise<Proyecto> {
    return (await cliente.put<Proyecto>(`${RUTA_PROYECTOS}/${id}`, solicitud)).data
  },

  async eliminarProyecto(id: number): Promise<void> {
    await cliente.delete(`${RUTA_PROYECTOS}/${id}`)
  },

  async crearActividad(idProyecto: number, solicitud: SolicitudActividad): Promise<Actividad> {
    return (await cliente.post<Actividad>(rutaActividades(idProyecto), solicitud)).data
  },

  async actualizarActividad(idProyecto: number, id: number, solicitud: SolicitudActividad): Promise<Actividad> {
    return (await cliente.put<Actividad>(`${rutaActividades(idProyecto)}/${id}`, solicitud)).data
  },

  async eliminarActividad(idProyecto: number, id: number): Promise<void> {
    await cliente.delete(`${rutaActividades(idProyecto)}/${id}`)
  }
}

export function extraerMensajeError(error: unknown, mensajePorDefecto: string): string {
  if (!isAxiosError(error) || !error.response) return mensajePorDefecto

  const erroresValidacion = error.response.data?.errors as Record<string, string[]> | undefined
  if (erroresValidacion) return Object.values(erroresValidacion).flat().join(' ')

  return error.response.data?.title ?? mensajePorDefecto
}
