<template>
  <div id="contenedor-panel">
    <h1>Panel del Proyecto EVM</h1>

    <div v-if="cargando" class="cargando">Cargando...</div>

    <div v-else-if="error" class="error">{{ error }}</div>

    <div v-else class="panel-completo">
      <SelectorProyecto />

      <div v-if="proyectoSeleccionado" class="proyecto-activo">
        <h2>{{ proyectoSeleccionado.nombre }}</h2>

        <PanelMetricasConsolidadas :metricas="proyectoSeleccionado.metricasConsolidadas" />

        <TablActividades :actividades="proyectoSeleccionado.actividades" />

        <GraficoEVM :actividades="proyectoSeleccionado.actividades" />
      </div>

      <div v-else class="sin-proyecto">
        <p>Selecciona un proyecto para comenzar</p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, computed } from 'vue'
import { useAlmacenProyecto } from '../Stores/almacenProyecto'
import SelectorProyecto from '../Components/SelectorProyecto.vue'
import PanelMetricasConsolidadas from '../Components/PanelMetricasConsolidadas.vue'
import TablActividades from '../Components/TablaActividades.vue'
import GraficoEVM from '../Components/GraficoEVM.vue'

const almacen = useAlmacenProyecto()

const cargando = computed(() => almacen.cargando)
const error = computed(() => almacen.error)
const proyectoSeleccionado = computed(() => almacen.proyectoSeleccionado)

onMounted(() => {
  almacen.cargarProyectos()
})
</script>

<style scoped>
#contenedor-panel {
  max-width: 1200px;
  margin: 0 auto;
}

h1 {
  color: #333;
  margin-bottom: 20px;
}

.cargando, .error {
  padding: 20px;
  text-align: center;
  border-radius: 8px;
}

.cargando {
  background: #e3f2fd;
  color: #1976d2;
}

.error {
  background: #ffebee;
  color: #c62828;
}

.panel-completo {
  display: flex;
  flex-direction: column;
  gap: 30px;
}

.sin-proyecto {
  padding: 40px;
  text-align: center;
  background: #f5f5f5;
  border-radius: 8px;
  color: #666;
}
</style>
