<template>
  <section class="seccion">
    <h2>PV, EV y AC por actividad</h2>
    <p
      v-if="actividades.length === 0"
      class="vacio"
    >
      Agrega actividades para ver la grafica.
    </p>
    <div
      v-show="actividades.length > 0"
      class="lienzo"
    >
      <canvas ref="lienzo" />
    </div>
  </section>
</template>

<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { Chart } from 'chart.js/auto'
import type { Actividad } from '../Types/tipos'

const props = defineProps<{ actividades: Actividad[] }>()

const lienzo = ref<HTMLCanvasElement | null>(null)
let grafico: Chart | null = null

function construirGrafico(): void {
  if (!lienzo.value) return
  grafico?.destroy()

  grafico = new Chart(lienzo.value, {
    type: 'bar',
    data: {
      labels: props.actividades.map(actividad => actividad.nombre),
      datasets: [
        { label: 'PV (valor planificado)', data: props.actividades.map(a => a.metricas.valorPlaneado), backgroundColor: '#1f5fbf' },
        { label: 'EV (valor ganado)', data: props.actividades.map(a => a.metricas.valorGanado), backgroundColor: '#1b7f3b' },
        { label: 'AC (costo real)', data: props.actividades.map(a => a.metricas.costoReal), backgroundColor: '#d97706' }
      ]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      scales: { y: { beginAtZero: true, title: { display: true, text: 'Monto' } } },
      plugins: { legend: { position: 'top' } }
    }
  })
}

onMounted(construirGrafico)
watch(() => props.actividades, construirGrafico, { deep: true })
onBeforeUnmount(() => grafico?.destroy())
</script>

<style scoped>
.lienzo {
  position: relative;
  height: 360px;
}

.vacio {
  color: var(--color-texto-suave);
}
</style>
