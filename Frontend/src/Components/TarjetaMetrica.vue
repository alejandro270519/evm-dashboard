<template>
  <div :class="['tarjeta', clase]">
    <div class="titulo">{{ titulo }}</div>
    <div class="valor">{{ valor.toFixed(2) }}</div>
    <div class="unidad">{{ unidad }}</div>
  </div>
</template>

<script setup lang="ts">
withDefaults(defineProps<{
  titulo: string
  valor: number
  unidad?: string
  clase?: string
}>(), {
  unidad: '',
  clase: ''
})
</script>

<style scoped>
.tarjeta {
  background: white;
  padding: 15px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  text-align: center;
  border-top: 4px solid #2196F3;
}

.tarjeta.positivo {
  border-top-color: #4caf50;
}

.tarjeta.negativo {
  border-top-color: #f44336;
}

.titulo {
  color: #666;
  font-size: 12px;
  font-weight: 600;
  text-transform: uppercase;
  margin-bottom: 8px;
}

.valor {
  color: #333;
  font-size: 24px;
  font-weight: 700;
  margin-bottom: 4px;
}

.unidad {
  color: #999;
  font-size: 12px;
}
</style>
