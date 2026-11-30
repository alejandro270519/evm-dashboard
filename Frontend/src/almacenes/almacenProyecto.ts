import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { servicioProyecto } from '../servicios/servicioProyecto'

export const useAlmacenProyecto = defineStore('proyecto', () => {
  const proyectos = ref<any[]>([])
  const proyectoSeleccionado = ref<any>(null)
  const actividades = ref<any[]>([])
  const cargando = ref(false)
  const error = ref('')

  const cargarProyectos = async () => {
    cargando.value = true
    try {
      proyectos.value = await servicioProyecto.obtenerTodos()
    } catch (err) {
      error.value = 'Error al cargar proyectos'
    } finally {
      cargando.value = false
    }
  }

  const seleccionarProyecto = async (id: number) => {
    cargando.value = true
    try {
      proyectoSeleccionado.value = await servicioProyecto.obtenerPorId(id)
      actividades.value = proyectoSeleccionado.value.actividades || []
    } catch (err) {
      error.value = 'Error al cargar proyecto'
    } finally {
      cargando.value = false
    }
  }

  const crearProyecto = async (datos: any) => {
    try {
      const nuevo = await servicioProyecto.crear(datos)
      proyectos.value.push(nuevo)
      return nuevo
    } catch (err) {
      error.value = 'Error al crear proyecto'
      throw err
    }
  }

  const actualizarProyecto = async (id: number, datos: any) => {
    try {
      const actualizado = await servicioProyecto.actualizar(id, datos)
      const indice = proyectos.value.findIndex(p => p.id === id)
      if (indice >= 0) {
        proyectos.value[indice] = actualizado
      }
      return actualizado
    } catch (err) {
      error.value = 'Error al actualizar proyecto'
      throw err
    }
  }

  return {
    proyectos,
    proyectoSeleccionado,
    actividades,
    cargando,
    error,
    cargarProyectos,
    seleccionarProyecto,
    crearProyecto,
    actualizarProyecto
  }
})
