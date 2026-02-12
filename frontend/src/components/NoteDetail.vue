<script setup lang="ts">
import type { Note } from '../stores/noteStore'
import { useI18n } from '../i18n'

const { t } = useI18n()

defineProps<{ note: Note | null; visible: boolean }>()
defineEmits<{ close: []; edit: [note: Note]; delete: [id: number] }>()

function formatDate(dateStr: string) {
  return new Date(dateStr).toLocaleDateString('en-US', {
    month: 'short',
    day: 'numeric',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  })
}
</script>

<template>
  <div v-if="visible && note" class="fixed inset-0 z-50 flex items-center justify-center bg-black/40 px-4" @click.self="$emit('close')">
    <div class="bg-white rounded-lg shadow-lg w-full max-w-lg max-h-[80vh] flex flex-col">
      <!-- Header -->
      <div class="flex items-start justify-between p-6 pb-0">
        <h2 class="text-xl font-semibold text-gray-800 break-words flex-1 mr-4">{{ note.title }}</h2>
        <button @click="$emit('close')" class="text-gray-400 hover:text-gray-600 cursor-pointer shrink-0">
          <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <line x1="18" y1="6" x2="6" y2="18" />
            <line x1="6" y1="6" x2="18" y2="18" />
          </svg>
        </button>
      </div>

      <!-- Dates -->
      <div class="px-6 pt-3 flex flex-wrap gap-4 text-xs text-gray-400">
        <span>{{ t('notes.createdAt') }}: {{ formatDate(note.createdAt) }}</span>
        <span>{{ t('notes.updatedAt') }}: {{ formatDate(note.updatedAt) }}</span>
      </div>

      <!-- Content -->
      <div class="p-6 flex-1 overflow-y-auto">
        <p v-if="note.content" class="text-sm text-gray-700 whitespace-pre-wrap leading-relaxed">{{ note.content }}</p>
        <p v-else class="text-sm text-gray-400 italic">{{ t('common.noContent') }}</p>
      </div>

      <!-- Actions -->
      <div class="flex justify-end gap-3 px-6 pb-6 border-t border-gray-100 pt-4">
        <button @click="$emit('edit', note)" class="px-4 py-2 text-sm text-blue-600 hover:text-blue-800 cursor-pointer">
          {{ t('common.edit') }}
        </button>
        <button @click="$emit('delete', note.id)" class="px-4 py-2 text-sm text-red-600 hover:text-red-800 cursor-pointer">
          {{ t('common.delete') }}
        </button>
      </div>
    </div>
  </div>
</template>
