import { ref, computed } from 'vue'
import en from './en.json'
import km from './km.json'

type Messages = typeof en
type Locale = 'en' | 'km'

const messages: Record<Locale, Messages> = { en, km }

const locale = ref<Locale>((localStorage.getItem('locale') as Locale) || 'en')

function setLocale(newLocale: Locale) {
  locale.value = newLocale
  localStorage.setItem('locale', newLocale)
}

function t(key: string): string {
  const keys = key.split('.')
  let result: any = messages[locale.value]
  for (const k of keys) {
    result = result?.[k]
  }
  return typeof result === 'string' ? result : key
}

export function useI18n() {
  return {
    t,
    locale: computed(() => locale.value),
    setLocale,
  }
}
