import api from './client'

export const getClients = () => api.get('/api/Clients').then(r => r.data)
export const createClient = (data) => api.post('/api/Clients', data).then(r => r.data)
