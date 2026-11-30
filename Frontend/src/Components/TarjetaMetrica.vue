<template>
  <div class="tarjeta">
    <div class="siglas">
      {{ siglas }}
    </div>
    <div class="nombre">
      {{ nombre }}
    </div>
    <div :class="['valor', claseTono]">
      {{ formatearMonto(valor) }}
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { formatearMonto } from '../Utils/formato'

const props = defineProps<{
  siglas: string
  nombre: string
  valor: number | null
  conTono?: boolean
}>()

const claseTono = computed(() => {
  if (!props.conTono || props.valor === null || props.valor === 0) return ''
  return props.valor > 0 ? 'texto-bien' : 'texto-mal'
})
</script>

<style scoped>
.tarjeta {
  padding: 12px 14px;
  border: 1px solid var(--color-borde);
  border-radius: var(--radio);
  background: var(--color-superficie);
}

.siglas {
  font-size: 12px;
  font-weight: 700;
  color: var(--color-principal);
}

.nombre {
  font-size: 12px;
  color: var(--color-texto-suave);
}

.valor {
  margin-top: 6px;
  font-size: 20px;
  font-weight: 600;
}
</style>
