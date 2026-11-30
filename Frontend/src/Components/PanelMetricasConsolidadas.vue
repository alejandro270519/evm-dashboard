<template>
  <div class="panel-metricas">
    <h3>Métricas Consolidadas del Proyecto</h3>
    <div class="grid-metricas">
      <TarjetaMetrica
        titulo="Valor Planeado"
        :valor="metricas.valorPlaneado"
        unidad="$"
      />
      <TarjetaMetrica
        titulo="Valor Ganado"
        :valor="metricas.valorGanado"
        unidad="$"
      />
      <TarjetaMetrica
        titulo="Costo Real"
        :valor="metricas.varianzaCosto + metricas.valorGanado"
        unidad="$"
      />
      <TarjetaMetrica
        titulo="Varianza Costo"
        :valor="metricas.varianzaCosto"
        :clase="metricas.varianzaCosto >= 0 ? 'positivo' : 'negativo'"
        unidad="$"
      />
      <TarjetaIndicador
        titulo="Índice de Costo"
        :valor="metricas.indiceCosto"
        :interpretacion="metricas.interpretacionCosto"
        :estado="metricas.indiceCosto > 1 ? 'bien' : metricas.indiceCosto < 1 ? 'mal' : 'neutral'"
      />
      <TarjetaIndicador
        titulo="Índice de Cronograma"
        :valor="metricas.indiceCronograma"
        :interpretacion="metricas.interpretacionCronograma"
        :estado="metricas.indiceCronograma > 1 ? 'bien' : metricas.indiceCronograma < 1 ? 'mal' : 'neutral'"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import TarjetaMetrica from './TarjetaMetrica.vue'
import TarjetaIndicador from './TarjetaIndicador.vue'

defineProps<{
  metricas: any
}>()
</script>

<style scoped>
.panel-metricas {
  margin-top: 20px;
}

h3 {
  margin-bottom: 20px;
}

.grid-metricas {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 15px;
}
</style>
