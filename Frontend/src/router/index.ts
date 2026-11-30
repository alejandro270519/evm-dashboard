import { createRouter, createWebHistory } from 'vue-router'
import VistaPanel from '../vistas/VistaPanel.vue'

const rutas = [
  {
    ruta: '/',
    nombre: 'panel',
    componente: VistaPanel
  }
]

const router = createRouter({
  historial: createWebHistory(),
  rutas: rutas.map(r => ({
    path: r.ruta,
    name: r.nombre,
    component: r.componente
  }))
})

export default router
