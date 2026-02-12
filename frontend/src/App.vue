<script setup lang="ts">
import { useAuthStore } from './stores/authStore'
import { useRouter } from 'vue-router'
import { useI18n } from './i18n'

const auth = useAuthStore()
const router = useRouter()
const { t, locale, setLocale } = useI18n()

function logout() {
  auth.logout()
  router.push('/login')
}
</script>

<template>
  <div class="min-h-screen bg-gray-50">
    <nav v-if="auth.isAuthenticated" class="bg-white shadow-sm border-b border-gray-200">
      <div class="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 h-14 flex items-center justify-between">
        <h1 class="text-lg font-semibold text-gray-800">{{ t('notes.title') }}</h1>
        <div class="flex items-center gap-4">
          <select
            :value="locale"
            @change="setLocale(($event.target as HTMLSelectElement).value as 'en' | 'km')"
            class="border border-gray-300 rounded-md px-2 py-1 text-sm bg-white focus:outline-none focus:ring-2 focus:ring-blue-500"
          >
            <option value="en">EN</option>
            <option value="km">KM</option>
          </select>
          <span class="text-sm text-gray-500">{{ auth.username }}</span>
          <button
            @click="logout"
            class="text-sm text-red-600 hover:text-red-800 cursor-pointer"
          >
            {{ t('common.logout') }}
          </button>
        </div>
      </div>
    </nav>
    <router-view />
  </div>
</template>
