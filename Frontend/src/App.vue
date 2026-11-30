<template>
  <div id="contenedor-principal">
    <EncabezadoPrincipal />
    <div id="contenedor-contenido">
      <BarraLateral />
      <main id="area-principal">
        <RouterView />
      </main>
    </div>
  </div>
</template>

<script setup lang="ts">
import EncabezadoPrincipal from './componentes/EncabezadoPrincipal.vue'
import BarraLateral from './componentes/BarraLateral.vue'
import { RouterView } from 'vue-router'
</script>

<style scoped>
#contenedor-principal {
  display: flex;
  flex-direction: column;
  height: 100vh;
}

#contenedor-contenido {
  display: flex;
  flex: 1;
  overflow: hidden;
}

#area-principal {
  flex: 1;
  overflow-y: auto;
  padding: 20px;
}
</style>
