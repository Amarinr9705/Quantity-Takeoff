import api from './client'

export const getMaterials = () => api.get('/api/Materials').then(r => r.data)
export const createMaterial = (data) => api.post('/api/Materials', data).then(r => r.data)
export const updateMaterial = (id, data) => api.put(`/api/Materials/${id}`, data).then(r => r.data)
export const updatePrice = (id, unitPrice) => api.put(`/api/Materials/${id}/price`, { unitPrice }).then(r => r.data)
export const deleteMaterial = (id) => api.delete(`/api/Materials/${id}`)
