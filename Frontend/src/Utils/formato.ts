import type { EstadoIndice } from '../Types/tipos'

const TEXTO_SIN_DATO = '-'
const DECIMALES_MONTO = 2
const DECIMALES_INDICE = 2
const INDICE_REFERENCIA = 1

const formateadorMonto = new Intl.NumberFormat('es-CO', {
  minimumFractionDigits: DECIMALES_MONTO,
  maximumFractionDigits: DECIMALES_MONTO
})

export function formatearMonto(valor: number | null): string {
  return valor === null ? TEXTO_SIN_DATO : formateadorMonto.format(valor)
}

export function formatearIndice(valor: number | null): string {
  return valor === null ? TEXTO_SIN_DATO : valor.toFixed(DECIMALES_INDICE)
}

export function estadoDeIndice(indice: number | null): EstadoIndice {
  if (indice === null) return 'sin-datos'
  return indice >= INDICE_REFERENCIA ? 'bien' : 'mal'
}
