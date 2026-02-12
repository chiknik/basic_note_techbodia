<script setup lang="ts">
import type { Note } from '../stores/noteStore'
import { useI18n } from '../i18n'

const { t } = useI18n()

defineProps<{ note: Note; viewMode?: 'grid' | 'list' }>()
defineEmits<{ edit: [note: Note]; delete: [id: number]; view: [note: Note] }>()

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
  <!-- Grid view -->
  <div v-if="viewMode !== 'list'" class="bg-white rounded-lg shadow-sm border border-gray-200 p-4 flex flex-col cursor-pointer hover:shadow-md transition-shadow" @click="$emit('view', note)">
    <div class="flex items-start justify-between mb-2">
      <h3 class="font-semibold text-gray-800 truncate flex-1 mr-2">{{ note.title }}</h3>
      <div class="flex gap-2 shrink-0" @click.stop>
        <button @click="$emit('edit', note)" class="text-xs text-blue-600 hover:text-blue-800 cursor-pointer">{{ t('common.edit') }}</button>
        <button @click="$emit('delete', note.id)" class="text-xs text-red-600 hover:text-red-800 cursor-pointer">{{ t('common.delete') }}</button>
      </div>
    </div>
    <p v-if="note.content" class="text-sm text-gray-600 flex-1 line-clamp-3 whitespace-pre-wrap">{{ note.content }}</p>
    <p v-else class="text-sm text-gray-400 italic flex-1">{{ t('common.noContent') }}</p>
    <p class="text-xs text-gray-400 mt-3">{{ formatDate(note.updatedAt) }}</p>
  </div>

  <!-- List view -->
  <div v-else class="bg-white border border-gray-200 px-4 py-3 flex items-center gap-4 first:rounded-t-lg last:rounded-b-lg border-b-0 last:border-b cursor-pointer hover:bg-gray-50 transition-colors" @click="$emit('view', note)">
    <div class="flex-1 min-w-0">
      <h3 class="font-semibold text-gray-800 truncate">{{ note.title }}</h3>
      <p v-if="note.content" class="text-sm text-gray-500 truncate mt-0.5">{{ note.content }}</p>
      <p v-else class="text-sm text-gray-400 italic mt-0.5">{{ t('common.noContent') }}</p>
    </div>
    <p class="text-xs text-gray-400 whitespace-nowrap shrink-0">{{ formatDate(note.updatedAt) }}</p>
    <div class="flex gap-2 shrink-0" @click.stop>
      <button @click="$emit('edit', note)" class="text-xs text-blue-600 hover:text-blue-800 cursor-pointer">{{ t('common.edit') }}</button>
      <button @click="$emit('delete', note.id)" class="text-xs text-red-600 hover:text-red-800 cursor-pointer">{{ t('common.delete') }}</button>
    </div>
  </div>
</template>
