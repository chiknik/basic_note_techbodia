<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { useNoteStore, type Note } from '../stores/noteStore'
import NoteList from '../components/NoteList.vue'
import NoteForm from '../components/NoteForm.vue'
import NoteDetail from '../components/NoteDetail.vue'
import { useI18n } from '../i18n'

const store = useNoteStore()
const { t } = useI18n()

const showForm = ref(false)
const editingNote = ref<Note | null>(null)
const viewMode = ref<'grid' | 'list'>((localStorage.getItem('viewMode') as 'grid' | 'list') || 'grid')

const showDetail = ref(false)
const viewingNote = ref<Note | null>(null)

function toggleViewMode() {
  viewMode.value = viewMode.value === 'grid' ? 'list' : 'grid'
  localStorage.setItem('viewMode', viewMode.value)
}

onMounted(() => store.fetchNotes())

watch([() => store.sortBy, () => store.sortOrder], () => store.fetchNotes())

let searchTimeout: ReturnType<typeof setTimeout>
watch(() => store.search, () => {
  clearTimeout(searchTimeout)
  searchTimeout = setTimeout(() => store.fetchNotes(), 300)
})

function openCreate() {
  editingNote.value = null
  showForm.value = true
}

function openEdit(note: Note) {
  showDetail.value = false
  editingNote.value = note
  showForm.value = true
}

function openView(note: Note) {
  viewingNote.value = note
  showDetail.value = true
}

async function handleSave(title: string, content: string) {
  if (editingNote.value) {
    await store.updateNote(editingNote.value.id, title, content)
  } else {
    await store.createNote(title, content)
  }
  showForm.value = false
}

async function handleDelete(id: number) {
  if (confirm(t('notes.confirmDelete'))) {
    showDetail.value = false
    await store.deleteNote(id)
  }
}
</script>

<template>
  <div class="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
    <!-- Toolbar -->
    <div class="flex flex-col sm:flex-row gap-3 mb-6">
      <input
        v-model="store.search"
        type="text"
        :placeholder="t('notes.searchPlaceholder')"
        class="flex-1 border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
      />
      <div class="flex gap-2">
        <select
          v-model="store.sortBy"
          class="border border-gray-300 rounded-md px-3 py-2 text-sm bg-white focus:outline-none focus:ring-2 focus:ring-blue-500"
        >
          <option value="CreatedAt">{{ t('notes.dateCreated') }}</option>
          <option value="UpdatedAt">{{ t('notes.dateUpdated') }}</option>
          <option value="Title">{{ t('notes.titleSort') }}</option>
        </select>
        <select
          v-model="store.sortOrder"
          class="border border-gray-300 rounded-md px-3 py-2 text-sm bg-white focus:outline-none focus:ring-2 focus:ring-blue-500"
        >
          <option value="desc">{{ t('notes.newest') }}</option>
          <option value="asc">{{ t('notes.oldest') }}</option>
        </select>
        <!-- View mode toggle -->
        <button
          @click="toggleViewMode"
          :title="viewMode === 'grid' ? t('notes.listView') : t('notes.gridView')"
          class="border border-gray-300 rounded-md px-3 py-2 text-sm bg-white hover:bg-gray-50 cursor-pointer focus:outline-none focus:ring-2 focus:ring-blue-500"
        >
          <!-- Grid icon -->
          <svg v-if="viewMode === 'list'" xmlns="http://www.w3.org/2000/svg" class="h-4 w-4 text-gray-600" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <rect x="3" y="3" width="7" height="7" rx="1" />
            <rect x="14" y="3" width="7" height="7" rx="1" />
            <rect x="3" y="14" width="7" height="7" rx="1" />
            <rect x="14" y="14" width="7" height="7" rx="1" />
          </svg>
          <!-- List icon -->
          <svg v-else xmlns="http://www.w3.org/2000/svg" class="h-4 w-4 text-gray-600" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <line x1="4" y1="6" x2="20" y2="6" />
            <line x1="4" y1="12" x2="20" y2="12" />
            <line x1="4" y1="18" x2="20" y2="18" />
          </svg>
        </button>
        <button
          @click="openCreate"
          class="bg-blue-600 text-white px-4 py-2 rounded-md text-sm font-medium hover:bg-blue-700 whitespace-nowrap cursor-pointer"
        >
          {{ t('notes.newNote') }}
        </button>
      </div>
    </div>

    <!-- Loading -->
    <div v-if="store.loading" class="text-center py-12 text-gray-400">{{ t('common.loading') }}</div>

    <!-- Notes -->
    <NoteList v-else :notes="store.notes" :viewMode="viewMode" @edit="openEdit" @delete="handleDelete" @view="openView" />

    <!-- Detail Modal -->
    <NoteDetail :visible="showDetail" :note="viewingNote" @close="showDetail = false" @edit="openEdit" @delete="handleDelete" />

    <!-- Edit/Create Modal -->
    <NoteForm :visible="showForm" :note="editingNote" @save="handleSave" @close="showForm = false" />
  </div>
</template>
