import api from './client'

export const getActivities = () => api.get('/api/Activities').then(r => r.data)
