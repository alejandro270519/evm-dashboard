<template>
  <section class="seccion">
    <div class="titulo-tabla">
      <h2>Actividades</h2>
      <button
        class="boton"
        @click="emit('crear')"
      >
        Nueva actividad
      </button>
    </div>

    <p
      v-if="actividades.length === 0"
      class="vacio"
    >
      Este proyecto aun no tiene actividades.
    </p>

    <div
      v-else
      class="contenedor-tabla"
    >
      <table>
        <thead>
          <tr>
            <th>Actividad</th>
            <th>BAC</th>
            <th>% plan.</th>
            <th>% real</th>
            <th>PV</th>
            <th>EV</th>
            <th>AC</th>
            <th>CV</th>
            <th>SV</th>
            <th>CPI</th>
            <th>SPI</th>
            <th>EAC</th>
            <th>VAC</th>
            <th>Acciones</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="actividad in actividades"
            :key="actividad.id"
          >
            <td class="nombre">
              {{ actividad.nombre }}
            </td>
            <td>{{ formatearMonto(actividad.presupuestoTotal) }}</td>
            <td>{{ actividad.progresoPlaneado }}</td>
            <td>{{ actividad.progresoActual }}</td>
            <td>{{ formatearMonto(actividad.metricas.valorPlaneado) }}</td>
            <td>{{ formatearMonto(actividad.metricas.valorGanado) }}</td>
            <td>{{ formatearMonto(actividad.metricas.costoReal) }}</td>
            <td :class="claseVarianza(actividad.metricas.varianzaCosto)">
              {{ formatearMonto(actividad.metricas.varianzaCosto) }}
            </td>
            <td :class="claseVarianza(actividad.metricas.varianzaCronograma)">
              {{ formatearMonto(actividad.metricas.varianzaCronograma) }}
            </td>
            <td
              :class="claseIndice(actividad.metricas.indiceCosto)"
              :title="actividad.metricas.interpretacionCosto"
            >
              {{ formatearIndice(actividad.metricas.indiceCosto) }}
            </td>
            <td
              :class="claseIndice(actividad.metricas.indiceCronograma)"
              :title="actividad.metricas.interpretacionCronograma"
            >
              {{ formatearIndice(actividad.metricas.indiceCronograma) }}
            </td>
            <td>{{ formatearMonto(actividad.metricas.costoEstimadoFinal) }}</td>
            <td :class="claseVarianza(actividad.metricas.varianzaFinal)">
              {{ formatearMonto(actividad.metricas.varianzaFinal) }}
            </td>
            <td class="acciones">
              <button
                class="boton boton-secundario boton-pequeno"
                @click="emit('editar', actividad)"
              >
                Editar
              </button>
              <button
                class="boton boton-peligro boton-pequeno"
                @click="emit('eliminar', actividad)"
              >
                Eliminar
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>
</template>

<script setup lang="ts">
import { estadoDeIndice, formatearIndice, formatearMonto } from '../Utils/formato'
import type { Actividad } from '../Types/tipos'

defineProps<{ actividades: Actividad[] }>()

const emit = defineEmits<{
  crear: []
  editar: [actividad: Actividad]
  eliminar: [actividad: Actividad]
}>()

function claseVarianza(valor: number | null): string {
  if (valor === null || valor === 0) return ''
  return valor > 0 ? 'texto-bien' : 'texto-mal'
}

function claseIndice(indice: number | null): string {
  const estado = estadoDeIndice(indice)
  if (estado === 'bien') return 'texto-bien negrita'
  return estado === 'mal' ? 'texto-mal negrita' : ''
}
</script>

<style scoped>
.titulo-tabla {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
}

.titulo-tabla h2 {
  margin: 0;
}

.vacio {
  color: var(--color-texto-suave);
}

.contenedor-tabla {
  overflow-x: auto;
}

table {
  width: 100%;
  border-collapse: collapse;
  font-size: 13px;
}

th,
td {
  padding: 8px 10px;
  border-bottom: 1px solid var(--color-borde);
  text-align: right;
  white-space: nowrap;
}

th:first-child,
td.nombre {
  text-align: left;
}

th {
  background: var(--color-fondo);
  font-weight: 600;
}

.negrita {
  font-weight: 700;
}

.acciones {
  display: flex;
  gap: 6px;
  justify-content: flex-end;
}
</style>
