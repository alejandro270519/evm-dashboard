<template>
  <div class="grafico-evm">
    <h3>Comparativa PV vs EV vs AC</h3>
    <div ref="contenedorGrafico" id="canvas-grafico"></div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import Chart from 'chart.js/auto'

const props = defineProps<{
  actividades: any[]
}>()

const contenedorGrafico = ref<HTMLElement | null>(null)
let grafico: Chart | null = null

onMounted(() => {
  if (contenedorGrafico.value && props.actividades.length > 0) {
    renderizarGrafico()
  }
})

const renderizarGrafico = () => {
  const etiquetas = props.actividades.map(a => a.nombre)
  const datosVP = props.actividades.map(a => a.metricas.valorPlaneado)
  const datosVG = props.actividades.map(a => a.metricas.valorGanado)
  const datosAC = props.actividades.map(a => a.costoReal)

  if (grafico) {
    grafico.destroy()
  }

  const canvas = document.createElement('canvas')
  contenedorGrafico.value?.appendChild(canvas)

  grafico = new Chart(canvas, {
    type: 'bar',
    data: {
      labels: etiquetas,
      datasets: [
        {
          label: 'Valor Planeado (VP)',
          data: datosVP,
          backgroundColor: '#2196F3',
          borderColor: '#1976D2',
          borderWidth: 1
        },
        {
          label: 'Valor Ganado (VG)',
          data: datosVG,
          backgroundColor: '#4CAF50',
          borderColor: '#388E3C',
          borderWidth: 1
        },
        {
          label: 'Costo Real (AC)',
          data: datosAC,
          backgroundColor: '#FF9800',
          borderColor: '#F57C00',
          borderWidth: 1
        }
      ]
    },
    options: {
      responsive: true,
      scales: {
        y: {
          beginAtZero: true,
          title: {
            display: true,
            text: 'Monto ($)'
          }
        }
      },
      plugins: {
        legend: {
          position: 'top'
        }
      }
    }
  })
}
</script>

<style scoped>
.grafico-evm {
  margin-top: 30px;
  padding: 20px;
  background: white;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

h3 {
  margin-top: 0;
  margin-bottom: 20px;
}

#canvas-grafico {
  position: relative;
  height: 400px;
}
</style>
