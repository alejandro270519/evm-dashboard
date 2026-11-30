<template>
  <div class="tabla-actividades">
    <h3>Actividades del Proyecto</h3>
    <table v-if="actividades.length > 0">
      <thead>
        <tr>
          <th>Nombre</th>
          <th>Presupuesto</th>
          <th>Progreso Planeado</th>
          <th>Progreso Actual</th>
          <th>Costo Real</th>
          <th>Varianza Costo</th>
          <th>Índice Costo</th>
          <th>Índice Cronograma</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="actividad in actividades" :key="actividad.id">
          <td>{{ actividad.nombre }}</td>
          <td>${{ actividad.presupuestoTotal.toFixed(2) }}</td>
          <td>{{ actividad.progresoPlaneado }}%</td>
          <td>{{ actividad.progresoActual }}%</td>
          <td>${{ actividad.costoReal.toFixed(2) }}</td>
          <td :class="actividad.metricas.varianzaCosto >= 0 ? 'positivo' : 'negativo'">
            ${{ actividad.metricas.varianzaCosto.toFixed(2) }}
          </td>
          <td :class="actividad.metricas.indiceCosto > 1 ? 'bien' : 'mal'">
            {{ actividad.metricas.indiceCosto.toFixed(2) }}
          </td>
          <td :class="actividad.metricas.indiceCronograma > 1 ? 'bien' : 'mal'">
            {{ actividad.metricas.indiceCronograma.toFixed(2) }}
          </td>
        </tr>
      </tbody>
    </table>
    <div v-else class="sin-actividades">
      No hay actividades registradas
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{
  actividades: any[]
}>()
</script>

<style scoped>
.tabla-actividades {
  margin-top: 20px;
}

h3 {
  margin-bottom: 15px;
}

table {
  width: 100%;
  border-collapse: collapse;
  background: white;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  border-radius: 8px;
  overflow: hidden;
}

th {
  background: #f5f5f5;
  padding: 12px;
  text-align: left;
  font-weight: 600;
  border-bottom: 2px solid #e0e0e0;
  font-size: 12px;
}

td {
  padding: 12px;
  border-bottom: 1px solid #e0e0e0;
}

tr:hover {
  background: #fafafa;
}

.positivo {
  color: #4caf50;
  font-weight: 600;
}

.negativo {
  color: #f44336;
  font-weight: 600;
}

.bien {
  color: #2196F3;
  font-weight: 600;
}

.mal {
  color: #ff9800;
  font-weight: 600;
}

.sin-actividades {
  padding: 40px;
  text-align: center;
  color: #999;
  background: #f9f9f9;
  border-radius: 8px;
}
</style>
