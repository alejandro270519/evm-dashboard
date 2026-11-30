<template>
  <div :class="['tarjeta', estado]">
    <div class="siglas">
      {{ siglas }}
    </div>
    <div class="nombre">
      {{ nombre }}
    </div>
    <div class="valor">
      {{ formatearIndice(valor) }}
    </div>
    <div class="estado">
      {{ textoEstado }} - {{ interpretacion }}
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { estadoDeIndice, formatearIndice } from '../Utils/formato'
import type { EstadoIndice } from '../Types/tipos'

const props = defineProps<{
  siglas: string
  nombre: string
  valor: number | null
  interpretacion: string
}>()

const TEXTOS_ESTADO: Record<EstadoIndice, string> = {
  bien: 'Va bien',
  mal: 'Alerta',
  'sin-datos': 'Sin datos'
}

const estado = computed(() => estadoDeIndice(props.valor))
const textoEstado = computed(() => TEXTOS_ESTADO[estado.value])
</script>

<style scoped>
.tarjeta {
  padding: 12px 14px;
  border: 1px solid var(--color-borde);
  border-left-width: 6px;
  border-radius: var(--radio);
  background: var(--color-superficie);
}

.tarjeta.bien {
  border-left-color: var(--color-bien);
}

.tarjeta.mal {
  border-left-color: var(--color-mal);
}

.tarjeta.sin-datos {
  border-left-color: var(--color-neutro);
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
  margin: 6px 0 2px;
  font-size: 26px;
  font-weight: 700;
}

.estado {
  font-size: 13px;
  font-weight: 600;
}

.bien .estado {
  color: var(--color-bien);
}

.mal .estado {
  color: var(--color-mal);
}

.sin-datos .estado {
  color: var(--color-neutro);
}
</style>
