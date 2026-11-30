import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import './Styles/principal.css'

createApp(App).use(createPinia()).mount('#aplicacion')
