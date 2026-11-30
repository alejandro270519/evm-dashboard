<template>
  <EncabezadoPrincipal />
  <main class="contenido-principal">
    <VistaPanel />
  </main>
</template>

<script setup lang="ts">
import EncabezadoPrincipal from './Components/EncabezadoPrincipal.vue'
import VistaPanel from './Views/VistaPanel.vue'
</script>

<style scoped>
.contenido-principal {
  max-width: 1280px;
  margin: 0 auto;
  padding: 24px 20px;
}
</style>
