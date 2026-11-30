import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import { extraerMensajeError, servicioProyecto } from '../Services/servicioProyecto'
import type { Proyecto, SolicitudActividad, SolicitudProyecto } from '../Types/tipos'

export const useAlmacenProyecto = defineStore('proyecto', () => {
  const proyectos = ref<Proyecto[]>([])
  const idSeleccionado = ref<number | null>(null)
  const cargando = ref(false)
  const error = ref('')

  const proyectoSeleccionado = computed(
    () => proyectos.value.find(proyecto => proyecto.id === idSeleccionado.value) ?? null
  )

  async function ejecutar(accion: () => Promise<void>, mensajeError: string): Promise<boolean> {
    error.value = ''
    try {
      await accion()
      return true
    } catch (causa) {
      error.value = extraerMensajeError(causa, mensajeError)
      return false
    }
  }

  async function refrescarProyecto(id: number): Promise<void> {
    const actualizado = await servicioProyecto.obtenerProyecto(id)
    const posicion = proyectos.value.findIndex(proyecto => proyecto.id === id)
    if (posicion >= 0) proyectos.value[posicion] = actualizado
  }

  async function cargarProyectos(): Promise<void> {
    cargando.value = true
    await ejecutar(async () => {
      proyectos.value = await servicioProyecto.obtenerProyectos()
      const sigueExistiendo = proyectos.value.some(proyecto => proyecto.id === idSeleccionado.value)
      if (!sigueExistiendo) idSeleccionado.value = proyectos.value[0]?.id ?? null
    }, 'No se pudieron cargar los proyectos. Verifica que el backend este en ejecucion.')
    cargando.value = false
  }

  function seleccionarProyecto(id: number | null): void {
    idSeleccionado.value = id
  }

  function crearProyecto(solicitud: SolicitudProyecto): Promise<boolean> {
    return ejecutar(async () => {
      const creado = await servicioProyecto.crearProyecto(solicitud)
      proyectos.value.push(creado)
      idSeleccionado.value = creado.id
    }, 'No se pudo crear el proyecto.')
  }

  function actualizarProyecto(id: number, solicitud: SolicitudProyecto): Promise<boolean> {
    return ejecutar(async () => {
      await servicioProyecto.actualizarProyecto(id, solicitud)
      await refrescarProyecto(id)
    }, 'No se pudo actualizar el proyecto.')
  }

  function eliminarProyecto(id: number): Promise<boolean> {
    return ejecutar(async () => {
      await servicioProyecto.eliminarProyecto(id)
      proyectos.value = proyectos.value.filter(proyecto => proyecto.id !== id)
      if (idSeleccionado.value === id) idSeleccionado.value = proyectos.value[0]?.id ?? null
    }, 'No se pudo eliminar el proyecto.')
  }

  function guardarActividad(idProyecto: number, solicitud: SolicitudActividad, idActividad?: number): Promise<boolean> {
    return ejecutar(async () => {
      if (idActividad === undefined) {
        await servicioProyecto.crearActividad(idProyecto, solicitud)
      } else {
        await servicioProyecto.actualizarActividad(idProyecto, idActividad, solicitud)
      }
      await refrescarProyecto(idProyecto)
    }, 'No se pudo guardar la actividad.')
  }

  function eliminarActividad(idProyecto: number, idActividad: number): Promise<boolean> {
    return ejecutar(async () => {
      await servicioProyecto.eliminarActividad(idProyecto, idActividad)
      await refrescarProyecto(idProyecto)
    }, 'No se pudo eliminar la actividad.')
  }

  return {
    proyectos,
    proyectoSeleccionado,
    cargando,
    error,
    cargarProyectos,
    seleccionarProyecto,
    crearProyecto,
    actualizarProyecto,
    eliminarProyecto,
    guardarActividad,
    eliminarActividad
  }
})
