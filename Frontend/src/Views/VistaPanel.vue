<template>
  <div>
    <p
      v-if="error"
      class="mensaje-error"
      role="alert"
    >
      {{ error }}
    </p>

    <SelectorProyecto />

    <p
      v-if="cargando"
      class="mensaje"
    >
      Cargando proyectos...
    </p>

    <template v-else-if="proyectoSeleccionado">
      <PanelMetricasConsolidadas :metricas="proyectoSeleccionado.metricasConsolidadas" />

      <FormularioActividad
        v-if="formularioVisible"
        :key="actividadEnEdicion?.id ?? 'nueva'"
        :actividad="actividadEnEdicion"
        @guardar="guardarActividad"
        @cancelar="cerrarFormulario"
      />

      <TablaActividades
        :actividades="proyectoSeleccionado.actividades"
        @crear="abrirFormulario(null)"
        @editar="abrirFormulario"
        @eliminar="eliminarActividad"
      />

      <GraficoEVM :actividades="proyectoSeleccionado.actividades" />
    </template>

    <p
      v-else
      class="mensaje"
    >
      Crea un proyecto para comenzar.
    </p>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { storeToRefs } from 'pinia'
import { useAlmacenProyecto } from '../Stores/almacenProyecto'
import SelectorProyecto from '../Components/SelectorProyecto.vue'
import PanelMetricasConsolidadas from '../Components/PanelMetricasConsolidadas.vue'
import FormularioActividad from '../Components/FormularioActividad.vue'
import TablaActividades from '../Components/TablaActividades.vue'
import GraficoEVM from '../Components/GraficoEVM.vue'
import type { Actividad, SolicitudActividad } from '../Types/tipos'

const almacen = useAlmacenProyecto()
const { cargando, error, proyectoSeleccionado } = storeToRefs(almacen)

const formularioVisible = ref(false)
const actividadEnEdicion = ref<Actividad | null>(null)

function abrirFormulario(actividad: Actividad | null): void {
  actividadEnEdicion.value = actividad
  formularioVisible.value = true
}

function cerrarFormulario(): void {
  formularioVisible.value = false
  actividadEnEdicion.value = null
}

async function guardarActividad(solicitud: SolicitudActividad): Promise<void> {
  const proyecto = proyectoSeleccionado.value
  if (!proyecto) return

  const guardada = await almacen.guardarActividad(proyecto.id, solicitud, actividadEnEdicion.value?.id)
  if (guardada) cerrarFormulario()
}

async function eliminarActividad(actividad: Actividad): Promise<void> {
  const proyecto = proyectoSeleccionado.value
  if (proyecto && window.confirm(`Eliminar la actividad "${actividad.nombre}"?`)) {
    await almacen.eliminarActividad(proyecto.id, actividad.id)
  }
}

onMounted(almacen.cargarProyectos)
</script>

<style scoped>
.mensaje {
  color: var(--color-texto-suave);
}
</style>
