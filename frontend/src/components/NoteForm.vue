<script setup lang="ts">
import { ref, watch } from 'vue'
import type { Note } from '../stores/noteStore'
import { useI18n } from '../i18n'

const { t } = useI18n()

const props = defineProps<{ note: Note | null; visible: boolean }>()
const emit = defineEmits<{ save: [title: string, content: string]; close: [] }>()

const title = ref('')
const content = ref('')

watch(
  () => props.visible,
  (val) => {
    if (val && props.note) {
      title.value = props.note.title
      content.value = props.note.content || ''
    } else if (val) {
      title.value = ''
      content.value = ''
    }
  }
)

function handleSubmit() {
  emit('save', title.value, content.value)
}
</script>

<template>
  <div v-if="visible" class="fixed inset-0 z-50 flex items-center justify-center bg-black/40 px-4" @click.self="$emit('close')">
    <div class="bg-white rounded-lg shadow-lg w-full max-w-md p-6">
      <h3 class="text-lg font-semibold text-gray-800 mb-4">
        {{ note ? t('notes.editNote') : t('notes.newNote') }}
      </h3>
      <form @submit.prevent="handleSubmit" class="space-y-4">
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">{{ t('notes.noteTitle') }} <span class="text-red-500">*</span></label>
          <input
            v-model="title"
            type="text"
            required
            maxlength="200"
            class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            :placeholder="t('notes.noteTitlePlaceholder')"
          />
        </div>
        <div>
          <label class="block text-sm font-medium text-gray-700 mb-1">{{ t('notes.noteContent') }}</label>
          <textarea
            v-model="content"
            rows="5"
            class="w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent resize-y"
            :placeholder="t('notes.noteContentPlaceholder')"
          ></textarea>
        </div>
        <div class="flex justify-end gap-3">
          <button type="button" @click="$emit('close')" class="px-4 py-2 text-sm text-gray-600 hover:text-gray-800 cursor-pointer">
            {{ t('common.cancel') }}
          </button>
          <button type="submit" class="px-4 py-2 bg-blue-600 text-white text-sm rounded-md hover:bg-blue-700 cursor-pointer">
            {{ note ? t('common.update') : t('common.create') }}
          </button>
        </div>
      </form>
    </div>
  </div>
</template>
