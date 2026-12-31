<template>
  <div class="layout">
    <header class="topbar">
      <RouterLink to="/" class="brand">Gestor de Turnos</RouterLink>
      <nav class="nav">
        <RouterLink to="/">Estado</RouterLink>
        <RouterLink to="/panel">Panel Profesional</RouterLink>
        <RouterLink to="/reservar/ejemplo">Link Cliente (Demo)</RouterLink>
      </nav>
    </header>

    <main>
      <RouterView />
    </main>
  </div>
</template>
