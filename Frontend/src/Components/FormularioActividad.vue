<template>
  <form
    class="seccion formulario"
    @submit.prevent="enviar"
  >
    <h2>{{ actividad ? 'Editar actividad' : 'Nueva actividad' }}</h2>

    <div class="campos">
      <label class="campo ancho">
        Nombre
        <input
          v-model="datos.nombre"
          type="text"
          maxlength="255"
          required
        >
      </label>
      <label class="campo">
        Presupuesto total planificado (BAC)
        <input
          v-model.number="datos.presupuestoTotal"
          type="number"
          min="0.01"
          step="0.01"
          required
        >
      </label>
      <label class="campo">
        Avance planificado a la fecha de corte (%)
        <input
          v-model.number="datos.progresoPlaneado"
          type="number"
          min="0"
          max="100"
          step="0.01"
          required
        >
      </label>
      <label class="campo">
        Avance real completado (%)
        <input
          v-model.number="datos.progresoActual"
          type="number"
          min="0"
          max="100"
          step="0.01"
          required
        >
      </label>
      <label class="campo">
        Costo real incurrido (AC)
        <input
          v-model.number="datos.costoReal"
          type="number"
          min="0"
          step="0.01"
          required
        >
      </label>
    </div>

    <div class="botones">
      <button
        type="submit"
        class="boton"
      >
        Guardar
      </button>
      <button
        type="button"
        class="boton boton-secundario"
        @click="emit('cancelar')"
      >
        Cancelar
      </button>
    </div>
  </form>
</template>

<script setup lang="ts">
import { reactive } from 'vue'
import type { Actividad, SolicitudActividad } from '../Types/tipos'

const props = defineProps<{ actividad: Actividad | null }>()

const emit = defineEmits<{
  guardar: [solicitud: SolicitudActividad]
  cancelar: []
}>()

const datos = reactive<SolicitudActividad>({
  nombre: props.actividad?.nombre ?? '',
  presupuestoTotal: props.actividad?.presupuestoTotal ?? 0,
  progresoPlaneado: props.actividad?.progresoPlaneado ?? 0,
  progresoActual: props.actividad?.progresoActual ?? 0,
  costoReal: props.actividad?.costoReal ?? 0
})

function enviar(): void {
  emit('guardar', { ...datos })
}
</script>

<style scoped>
.campos {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
  gap: 12px;
}

.ancho {
  grid-column: 1 / -1;
}

.botones {
  display: flex;
  gap: 8px;
  margin-top: 16px;
}
</style>
