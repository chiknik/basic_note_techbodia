import { defineStore } from 'pinia'
import { ref } from 'vue'
import api from '../api/axios'

export interface Note {
  id: number
  title: string
  content: string | null
  createdAt: string
  updatedAt: string
}

export const useNoteStore = defineStore('notes', () => {
  const notes = ref<Note[]>([])
  const loading = ref(false)
  const search = ref('')
  const sortBy = ref('CreatedAt')
  const sortOrder = ref('desc')

  async function fetchNotes() {
    loading.value = true
    try {
      const { data } = await api.get('/notes', {
        params: {
          search: search.value || undefined,
          sortBy: sortBy.value,
          sortOrder: sortOrder.value,
        },
      })
      notes.value = data
    } finally {
      loading.value = false
    }
  }

  async function createNote(title: string, content: string) {
    const { data } = await api.post('/notes', { title, content })
    notes.value.unshift(data)
  }

  async function updateNote(id: number, title: string, content: string) {
    const { data } = await api.put(`/notes/${id}`, { title, content })
    const idx = notes.value.findIndex((n) => n.id === id)
    if (idx !== -1) notes.value[idx] = data
  }

  async function deleteNote(id: number) {
    await api.delete(`/notes/${id}`)
    notes.value = notes.value.filter((n) => n.id !== id)
  }

  return { notes, loading, search, sortBy, sortOrder, fetchNotes, createNote, updateNote, deleteNote }
})
