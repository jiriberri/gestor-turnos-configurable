<script setup>
import { onMounted, ref } from 'vue'
import { getHealth } from '../api/httpClient'

const status = ref('loading')
const health = ref(null)
const errorMessage = ref('')

async function checkApi() {
  status.value = 'loading'
  errorMessage.value = ''
  try {
    health.value = await getHealth()
    status.value = 'ok'
  } catch (err) {
    status.value = 'error'
    errorMessage.value = err instanceof Error ? err.message : 'No se pudo conectar con la API.'
  }
}

onMounted(checkApi)
</script>

<template>
  <section class="card">
    <h1>Estado del Sistema (Fase 0)</h1>
    <p>Verificación inicial de conectividad entre Vue 3 y la API .NET.</p>

    <div v-if="status === 'loading'">
      <span class="badge badge-loading">Consultando API...</span>
    </div>

    <div v-else-if="status === 'ok'">
      <span class="badge badge-ok">API Conectada</span>
      <ul>
        <li><strong>Servicio:</strong> {{ health.service }}</li>
        <li><strong>Estado:</strong> {{ health.status }}</li>
        <li><strong>Hora del servidor:</strong> {{ health.timestamp }}</li>
        <li><strong>Zona horaria:</strong> {{ health.timeZone }}</li>
      </ul>
    </div>

    <div v-else>
      <span class="badge badge-error">API no disponible</span>
      <p>{{ errorMessage }}</p>
      <button type="button" @click="checkApi">Reintentar</button>
    </div>
  </section>
</template>
