import api from './client'

export const getProjects = () => api.get('/api/Projects').then(r => r.data)
export const getProject = (id) => api.get(`/api/Projects/${id}`).then(r => r.data)
export const createProject = (data) => api.post('/api/Projects', data).then(r => r.data)
export const updateProject = (id, data) => api.put(`/api/Projects/${id}`, data).then(r => r.data)
export const deleteProject = (id) => api.delete(`/api/Projects/${id}`)

export const getProjectActivities = (id) => api.get(`/api/Projects/${id}/activities`).then(r => r.data)
export const generateBudget = (id) => api.post(`/api/Projects/${id}/budget`).then(r => r.data)
export const getBudget = (id) => api.get(`/api/Projects/${id}/budget`).then(r => r.data)
