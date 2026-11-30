<template>
  <aside id="barra-lateral">
    <div class="menu">
      <h3>Menú</h3>
      <ul>
        <li><a href="/">📋 Panel</a></li>
        <li><a href="/">⚙️ Configuración</a></li>
        <li><a href="/">📖 Ayuda</a></li>
      </ul>
    </div>
    <div class="info">
      <p><small>Versión 1.0.0</small></p>
      <p><small>© 2024 EVM Dashboard</small></p>
    </div>
  </aside>
</template>

<script setup lang="ts">
</script>

<style scoped>
#barra-lateral {
  width: 250px;
  background: #f5f5f5;
  border-right: 1px solid #ddd;
  padding: 20px;
  display: flex;
  flex-direction: column;
  height: 100%;
  overflow-y: auto;
}

.menu h3 {
  margin: 0 0 15px 0;
  color: #333;
  font-size: 14px;
  text-transform: uppercase;
}

.menu ul {
  list-style: none;
  margin: 0;
  padding: 0;
}

.menu li {
  margin-bottom: 10px;
}

.menu a {
  display: block;
  color: #666;
  text-decoration: none;
  padding: 8px 12px;
  border-radius: 4px;
  transition: background 0.3s;
}

.menu a:hover {
  background: #e0e0e0;
  color: #333;
}

.info {
  margin-top: auto;
  padding-top: 20px;
  border-top: 1px solid #ddd;
  font-size: 12px;
  color: #999;
}

.info p {
  margin: 5px 0;
}
</style>
