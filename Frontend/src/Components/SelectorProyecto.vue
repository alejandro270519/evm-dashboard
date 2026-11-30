<template>
  <section class="seccion">
    <div class="barra">
      <label class="campo seleccion">
        Proyecto
        <select
          :value="proyectoSeleccionado?.id ?? ''"
          @change="seleccionar"
        >
          <option
            v-if="proyectos.length === 0"
            value=""
          >No hay proyectos</option>
          <option
            v-for="proyecto in proyectos"
            :key="proyecto.id"
            :value="proyecto.id"
          >
            {{ proyecto.nombre }}
          </option>
        </select>
      </label>

      <div class="botones">
        <button
          class="boton"
          @click="abrirFormulario('crear')"
        >
          Nuevo proyecto
        </button>
        <button
          class="boton boton-secundario"
          :disabled="!proyectoSeleccionado"
          @click="abrirFormulario('editar')"
        >
          Editar
        </button>
        <button
          class="boton boton-peligro"
          :disabled="!proyectoSeleccionado"
          @click="eliminar"
        >
          Eliminar
        </button>
      </div>
    </div>

    <form
      v-if="modoFormulario"
      class="formulario"
      @submit.prevent="guardar"
    >
      <label class="campo">
        Nombre del proyecto
        <input
          v-model="datos.nombre"
          type="text"
          maxlength="255"
          required
        >
      </label>
      <label class="campo">
        Presupuesto total
        <input
          v-model.number="datos.presupuestoTotal"
          type="number"
          min="0.01"
          step="0.01"
          required
        >
      </label>
      <button
        type="submit"
        class="boton"
      >
        Guardar
      </button>
      <button
        type="button"
        class="boton boton-secundario"
        @click="modoFormulario = null"
      >
        Cancelar
      </button>
    </form>
  </section>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { storeToRefs } from 'pinia'
import { useAlmacenProyecto } from '../Stores/almacenProyecto'
import type { SolicitudProyecto } from '../Types/tipos'

type ModoFormulario = 'crear' | 'editar'

const almacen = useAlmacenProyecto()
const { proyectos, proyectoSeleccionado } = storeToRefs(almacen)

const modoFormulario = ref<ModoFormulario | null>(null)
const datos = reactive<SolicitudProyecto>({ nombre: '', presupuestoTotal: 0 })

function seleccionar(evento: Event): void {
  almacen.seleccionarProyecto(Number((evento.target as HTMLSelectElement).value))
}

function abrirFormulario(modo: ModoFormulario): void {
  const base = modo === 'editar' ? proyectoSeleccionado.value : null
  datos.nombre = base?.nombre ?? ''
  datos.presupuestoTotal = base?.presupuestoTotal ?? 0
  modoFormulario.value = modo
}

async function guardar(): Promise<void> {
  const proyecto = proyectoSeleccionado.value
  const guardado = modoFormulario.value === 'editar' && proyecto
    ? await almacen.actualizarProyecto(proyecto.id, { ...datos })
    : await almacen.crearProyecto({ ...datos })

  if (guardado) modoFormulario.value = null
}

async function eliminar(): Promise<void> {
  const proyecto = proyectoSeleccionado.value
  if (!proyecto) return
  if (window.confirm(`Se eliminara el proyecto "${proyecto.nombre}" y todas sus actividades. Continuar?`)) {
    await almacen.eliminarProyecto(proyecto.id)
  }
}
</script>

<style scoped>
.barra {
  display: flex;
  flex-wrap: wrap;
  gap: 16px;
  align-items: flex-end;
  justify-content: space-between;
}

.seleccion {
  min-width: 280px;
}

.botones {
  display: flex;
  gap: 8px;
}

.formulario {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
  align-items: flex-end;
  margin-top: 16px;
  padding-top: 16px;
  border-top: 1px solid var(--color-borde);
}

button:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}
</style>
