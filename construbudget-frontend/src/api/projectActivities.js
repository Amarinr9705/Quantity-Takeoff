import api from './client'

export const addActivity = (data) => api.post('/api/ProjectActivities', data).then(r => r.data)
export const updateActivity = (id, data) => api.put(`/api/ProjectActivities/${id}`, data).then(r => r.data)
export const deleteActivity = (id) => api.delete(`/api/ProjectActivities/${id}`)
