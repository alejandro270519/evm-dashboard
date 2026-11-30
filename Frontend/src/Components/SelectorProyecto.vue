<template>
  <div class="selector-proyecto">
    <label>Selecciona un Proyecto:</label>
    <select v-model="idSeleccionado" @change="seleccionar">
      <option value="">-- Elige un proyecto --</option>
      <option v-for="proyecto in proyectos" :key="proyecto.id" :value="proyecto.id">
        {{ proyecto.nombre }}
      </option>
    </select>
    <button @click="mostrarFormularioCrear = !mostrarFormularioCrear">
      + Nuevo Proyecto
    </button>

    <div v-if="mostrarFormularioCrear" class="formulario-crear">
      <h3>Crear Nuevo Proyecto</h3>
      <input v-model="nuevoProyecto.nombre" placeholder="Nombre del proyecto" />
      <input v-model.number="nuevoProyecto.presupuestoTotal" placeholder="Presupuesto Total" type="number" />
      <button @click="crear">Crear</button>
      <button @click="mostrarFormularioCrear = false">Cancelar</button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useAlmacenProyecto } from '../Stores/almacenProyecto'

const almacen = useAlmacenProyecto()
const proyectos = computed(() => almacen.proyectos)

const idSeleccionado = ref('')
const mostrarFormularioCrear = ref(false)
const nuevoProyecto = ref({ nombre: '', presupuestoTotal: 0 })

const seleccionar = () => {
  if (idSeleccionado.value) {
    almacen.seleccionarProyecto(Number(idSeleccionado.value))
  }
}

const crear = async () => {
  if (nuevoProyecto.value.nombre && nuevoProyecto.value.presupuestoTotal > 0) {
    await almacen.crearProyecto(nuevoProyecto.value)
    nuevoProyecto.value = { nombre: '', presupuestoTotal: 0 }
    mostrarFormularioCrear.value = false
  }
}
</script>

<style scoped>
.selector-proyecto {
  padding: 15px;
  background: #f9f9f9;
  border-radius: 8px;
  margin-bottom: 20px;
}

label {
  display: block;
  margin-bottom: 10px;
  font-weight: 600;
}

select, input {
  padding: 8px;
  border: 1px solid #ddd;
  border-radius: 4px;
  margin-right: 10px;
  font-size: 14px;
}

select {
  min-width: 300px;
}

button {
  padding: 8px 15px;
  background: #2196F3;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-weight: 600;
}

button:hover {
  background: #1976D2;
}

.formulario-crear {
  margin-top: 15px;
  padding: 15px;
  background: white;
  border: 1px solid #ddd;
  border-radius: 4px;
}

.formulario-crear h3 {
  margin-top: 0;
}

.formulario-crear input {
  display: block;
  width: 100%;
  margin-bottom: 10px;
  padding: 10px;
}

.formulario-crear button {
  margin-right: 10px;
  margin-top: 10px;
}
</style>
