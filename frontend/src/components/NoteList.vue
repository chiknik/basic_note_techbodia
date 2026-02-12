<script setup lang="ts">
import type { Note } from '../stores/noteStore'
import NoteCard from './NoteCard.vue'
import { useI18n } from '../i18n'

const { t } = useI18n()

defineProps<{ notes: Note[]; viewMode?: 'grid' | 'list' }>()
defineEmits<{ edit: [note: Note]; delete: [id: number]; view: [note: Note] }>()
</script>

<template>
  <div v-if="notes.length === 0" class="text-center py-12 text-gray-400">
    <p class="text-lg">{{ t('notes.noNotesYet') }}</p>
    <p class="text-sm mt-1">{{ t('notes.noNotesHint') }}</p>
  </div>

  <!-- Grid layout -->
  <div v-else-if="viewMode !== 'list'" class="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
    <NoteCard
      v-for="note in notes"
      :key="note.id"
      :note="note"
      viewMode="grid"
      @edit="$emit('edit', $event)"
      @delete="$emit('delete', $event)"
      @view="$emit('view', $event)"
    />
  </div>

  <!-- List layout -->
  <div v-else class="shadow-sm rounded-lg">
    <NoteCard
      v-for="note in notes"
      :key="note.id"
      :note="note"
      viewMode="list"
      @edit="$emit('edit', $event)"
      @delete="$emit('delete', $event)"
      @view="$emit('view', $event)"
    />
  </div>
</template>
