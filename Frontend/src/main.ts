import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import router from './router'
import './estilos/principal.css'

const aplicacion = createApp(App)

aplicacion.use(createPinia())
aplicacion.use(router)

aplicacion.mount('#aplicacion')
