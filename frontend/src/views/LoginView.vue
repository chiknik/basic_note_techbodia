<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/authStore'
import { useI18n } from '../i18n'

const auth = useAuthStore()
const router = useRouter()
const { t } = useI18n()

const isRegister = ref(false)
const username = ref('')
const email = ref('')
const password = ref('')
const error = ref('')
const loading = ref(false)

async function handleSubmit() {
  error.value = ''
  loading.value = true
  try {
    if (isRegister.value) {
      await auth.register(username.value, email.value, password.value)
    } else {
      await auth.login(email.value, password.value)
    }
    router.push('/')
  } catch (e: any) {
    error.value = e.response?.data?.message || t('auth.errorGeneric')
  } finally {
    loading.value = false
  }
}

function toggleMode() {
  isRegister.value = !isRegister.value
  error.value = ''
}
</script>

<template>
  <div class="min-h-screen flex items-center justify-center px-4">
    <div class="w-full max-w-sm">
      <h2 class="text-2xl font-bold text-gray-800 text-center mb-6">
        {{ isRegister ? t('auth.createAccount') : t('auth.signIn') }}
      </h2>

      <form @submit.prevent="handleSubmit" class="bg-white rounded-lg shadow-sm border border-gray-200 p-6 space-y-4">
        <div v-if="error" class="bg-red-50 text-red-600 text-sm rounded-md p-3">
          {{ error }}
        </div>

        <div v-if="isRegister">
          <label class="block text-sm font-medium text-gray-700 mb-1">{{ t('auth.username') }} <span class="text-red-500">*</span></label>
          <input
            v-model="username"
            type="text"
            required
            minlength="2"
            class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            :placeholder="t('auth.usernamePlaceholder')"
          />
        </div>

        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">{{ t('auth.email') }} <span class="text-red-500">*</span></label>
          <input
            v-model="email"
            type="email"
            required
            class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            :placeholder="t('auth.emailPlaceholder')"
          />
        </div>

        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">{{ t('auth.password') }} <span class="text-red-500">*</span></label>
          <input
            v-model="password"
            type="password"
            required
            minlength="6"
            class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            :placeholder="t('auth.passwordPlaceholder')"
          />
        </div>

        <button
          type="submit"
          :disabled="loading"
          class="w-full bg-blue-600 text-white py-2 rounded-md text-sm font-medium hover:bg-blue-700 disabled:opacity-50 cursor-pointer"
        >
          {{ loading ? t('common.pleaseWait') : isRegister ? t('auth.register') : t('auth.signIn') }}
        </button>

        <p class="text-center text-sm text-gray-500">
          {{ isRegister ? t('auth.alreadyHaveAccount') : t('auth.dontHaveAccount') }}
          <button type="button" @click="toggleMode" class="text-blue-600 hover:underline cursor-pointer">
            {{ isRegister ? t('auth.signIn') : t('auth.register') }}
          </button>
        </p>
      </form>
    </div>
  </div>
</template>
