<template>
  <section class="seccion">
    <h2>Indicadores consolidados del proyecto</h2>

    <div class="indices">
      <TarjetaIndicador
        siglas="CPI"
        nombre="Indice de desempeno de costo"
        :valor="metricas.indiceCosto"
        :interpretacion="metricas.interpretacionCosto"
      />
      <TarjetaIndicador
        siglas="SPI"
        nombre="Indice de desempeno de cronograma"
        :valor="metricas.indiceCronograma"
        :interpretacion="metricas.interpretacionCronograma"
      />
    </div>

    <div class="valores">
      <TarjetaMetrica
        siglas="BAC"
        nombre="Presupuesto total"
        :valor="metricas.presupuestoTotal"
      />
      <TarjetaMetrica
        siglas="PV"
        nombre="Valor planificado"
        :valor="metricas.valorPlaneado"
      />
      <TarjetaMetrica
        siglas="EV"
        nombre="Valor ganado"
        :valor="metricas.valorGanado"
      />
      <TarjetaMetrica
        siglas="AC"
        nombre="Costo real"
        :valor="metricas.costoReal"
      />
      <TarjetaMetrica
        siglas="CV"
        nombre="Varianza de costo"
        :valor="metricas.varianzaCosto"
        con-tono
      />
      <TarjetaMetrica
        siglas="SV"
        nombre="Varianza de cronograma"
        :valor="metricas.varianzaCronograma"
        con-tono
      />
      <TarjetaMetrica
        siglas="EAC"
        nombre="Estimado al completar"
        :valor="metricas.costoEstimadoFinal"
      />
      <TarjetaMetrica
        siglas="VAC"
        nombre="Varianza al completar"
        :valor="metricas.varianzaFinal"
        con-tono
      />
    </div>
  </section>
</template>

<script setup lang="ts">
import TarjetaIndicador from './TarjetaIndicador.vue'
import TarjetaMetrica from './TarjetaMetrica.vue'
import type { MetricasEVM } from '../Types/tipos'

defineProps<{ metricas: MetricasEVM }>()
</script>

<style scoped>
.indices {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
  gap: 12px;
  margin-bottom: 12px;
}

.valores {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(160px, 1fr));
  gap: 12px;
}
</style>
