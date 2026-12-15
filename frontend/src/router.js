import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
import { getToken } from './api/auth.js'

export const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'ticket-list',
      component: TicketList,
    },
    {
      path: '/new',
      name: 'ticket-new',
      component: TicketNew,
    },
    {
      path: '/login',
      name: 'login',
      component: Login,
    },
    {
      path: '/:pathMatch(.*)*',
      redirect: '/',
    },
  ],
  scrollBehavior: () => ({ top: 0 }),
})

router.beforeEach((to) => {
  if (to.name === 'login') {
    return true
  }

  if (!getToken()) {
    return {
      name: 'login',
      query: { redirect: to.fullPath },
    }
  }

  return true
})
