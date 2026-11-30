export interface MetricasEVM {
  presupuestoTotal: number
  valorPlaneado: number
  valorGanado: number
  costoReal: number
  varianzaCosto: number
  varianzaCronograma: number
  indiceCosto: number | null
  indiceCronograma: number | null
  costoEstimadoFinal: number | null
  varianzaFinal: number | null
  interpretacionCosto: string
  interpretacionCronograma: string
}

export interface Actividad {
  id: number
  nombre: string
  presupuestoTotal: number
  progresoPlaneado: number
  progresoActual: number
  costoReal: number
  metricas: MetricasEVM
}

export interface Proyecto {
  id: number
  nombre: string
  presupuestoTotal: number
  actividades: Actividad[]
  metricasConsolidadas: MetricasEVM
}

export interface SolicitudProyecto {
  nombre: string
  presupuestoTotal: number
}

export interface SolicitudActividad {
  nombre: string
  presupuestoTotal: number
  progresoPlaneado: number
  progresoActual: number
  costoReal: number
}

export type EstadoIndice = 'bien' | 'mal' | 'sin-datos'
