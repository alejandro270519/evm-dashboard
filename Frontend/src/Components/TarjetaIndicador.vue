<template>
  <div :class="['tarjeta-indicador', estado]">
    <div class="titulo">{{ titulo }}</div>
    <div class="valor">{{ valor.toFixed(2) }}</div>
    <div class="interpretacion">{{ interpretacion }}</div>
    <div class="estado-visual">
      <span v-if="estado === 'bien'" class="icono">✓</span>
      <span v-else-if="estado === 'mal'" class="icono">✗</span>
      <span v-else class="icono">≈</span>
    </div>
  </div>
</template>

<script setup lang="ts">
withDefaults(defineProps<{
  titulo: string
  valor: number
  interpretacion: string
  estado: 'bien' | 'mal' | 'neutral'
}>(), {
  estado: 'neutral'
})
</script>

<style scoped>
.tarjeta-indicador {
  background: white;
  padding: 15px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  text-align: center;
  border-left: 4px solid #9e9e9e;
  position: relative;
}

.tarjeta-indicador.bien {
  border-left-color: #4caf50;
}

.tarjeta-indicador.mal {
  border-left-color: #f44336;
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
  margin-bottom: 8px;
}

.interpretacion {
  color: #666;
  font-size: 12px;
  margin-bottom: 10px;
  font-weight: 500;
}

.estado-visual {
  display: flex;
  justify-content: center;
}

.icono {
  width: 24px;
  height: 24px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 700;
  color: white;
}

.tarjeta-indicador.bien .icono {
  background: #4caf50;
}

.tarjeta-indicador.mal .icono {
  background: #f44336;
}

.tarjeta-indicador.neutral .icono {
  background: #9e9e9e;
}
</style>
