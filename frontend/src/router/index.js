import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '../views/HomeView.vue'
import PanelView from '../views/PanelView.vue'
import BookingView from '../views/BookingView.vue'

const routes = [
  {
    path: '/',
    name: 'home',
    component: HomeView,
  },
  {
    path: '/panel',
    name: 'panel',
    component: PanelView,
  },
  {
    path: '/reservar/:slug',
    name: 'booking',
    component: BookingView,
    props: true,
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
