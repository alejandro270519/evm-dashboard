import axios from 'axios'

const clienteAPI = axios.create({
  baseURL: 'http://localhost:5000/api',
  headers: {
    'Content-Type': 'application/json'
  }
})

export const servicioProyecto = {
  async obtenerTodos() {
    const respuesta = await clienteAPI.get('/proyectos')
    return respuesta.data
  },

  async obtenerPorId(id: number) {
    const respuesta = await clienteAPI.get(`/proyectos/${id}`)
    return respuesta.data
  },

  async crear(datos: any) {
    const respuesta = await clienteAPI.post('/proyectos', datos)
    return respuesta.data
  },

  async actualizar(id: number, datos: any) {
    const respuesta = await clienteAPI.put(`/proyectos/${id}`, datos)
    return respuesta.data
  },

  async eliminar(id: number) {
    await clienteAPI.delete(`/proyectos/${id}`)
  }
}

export const servicioActividad = {
  async obtenerPorProyecto(idProyecto: number) {
    const respuesta = await clienteAPI.get(`/proyectos/${idProyecto}/actividades`)
    return respuesta.data
  },

  async crear(idProyecto: number, datos: any) {
    const respuesta = await clienteAPI.post(`/proyectos/${idProyecto}/actividades`, datos)
    return respuesta.data
  },

  async actualizar(idProyecto: number, id: number, datos: any) {
    const respuesta = await clienteAPI.put(`/proyectos/${idProyecto}/actividades/${id}`, datos)
    return respuesta.data
  },

  async eliminar(idProyecto: number, id: number) {
    await clienteAPI.delete(`/proyectos/${idProyecto}/actividades/${id}`)
  }
}
