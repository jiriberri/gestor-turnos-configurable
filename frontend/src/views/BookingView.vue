<script setup>
defineProps({
  slug: {
    type: String,
    required: true,
  },
})
</script>

<template>
  <section class="card">
    <h1>Reserva de Turno</h1>
    <p>Profesional seleccionado: <strong>{{ slug }}</strong></p>
    <p>
      Espacio reservado para la <strong>Fase 5</strong>: catálogo de servicios activos, horarios
      disponibles en tiempo real y solicitud de turno sin contraseña.
    </p>
  </section>
</template>
