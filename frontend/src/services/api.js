import axios from 'axios'

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5000',
  headers: {
    'Content-Type': 'application/json',
  },
})

export const getMovies = async () => {
  const { data } = await api.get('/api/movies')
  return data
}

export const getShowtimesByDate = async (date) => {
  const { data } = await api.get('/api/showtimes', {
    params: { date },
  })
  return data
}

export const getSeatsByShowtime = async (showtimeId) => {
  const { data } = await api.get(`/api/showtimes/${showtimeId}/seats`)
  return data
}

export const purchaseTicket = async (payload) => {
  const { data } = await api.post('/api/tickets/purchase', payload)
  return data
}

export default api
