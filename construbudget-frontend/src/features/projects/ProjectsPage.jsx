import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getProjects, createProject, deleteProject } from '../../api/projects'
import { getClients, createClient } from '../../api/clients'
import { formatDate } from '../../utils/format'
import Modal from '../../components/Modal'
import ErrorAlert from '../../components/ErrorAlert'

const STATUS_LABEL = { Draft: 'Borrador', Active: 'Activo', Completed: 'Completado' }
const STATUS_COLOR = {
  Draft: 'bg-gray-100 text-gray-600',
  Active: 'bg-green-100 text-green-700',
  Completed: 'bg-blue-100 text-blue-700',
}

const emptyProject = { name: '', address: '', status: 'Draft', clientId: '' }
const emptyClient = { name: '', phone: '', email: '' }

export default function ProjectsPage() {
  const [projects, setProjects] = useState([])
  const [clients, setClients] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [showProject, setShowProject] = useState(false)
  const [showClient, setShowClient] = useState(false)
  const [form, setForm] = useState(emptyProject)
  const [clientForm, setClientForm] = useState(emptyClient)
  const [saving, setSaving] = useState(false)

  const load = () =>
    Promise.all([getProjects(), getClients()])
      .then(([p, c]) => { setProjects(p); setClients(c) })
      .catch(() => setError('Error al cargar datos'))
      .finally(() => setLoading(false))

  useEffect(() => { load() }, [])

  const handleCreateClient = async (e) => {
    e.preventDefault()
    setSaving(true)
    setError('')
    try {
      const newClient = await createClient(clientForm)
      setClients(prev => [...prev, newClient])
      setForm(f => ({ ...f, clientId: String(newClient.id) }))
      setShowClient(false)
      setClientForm(emptyClient)
    } catch (err) {
      setError(err.response?.data?.error ?? 'Error al crear cliente')
    } finally {
      setSaving(false)
    }
  }

  const handleCreateProject = async (e) => {
    e.preventDefault()
    setSaving(true)
    setError('')
    try {
      await createProject({ ...form, clientId: parseInt(form.clientId) })
      setShowProject(false)
      setForm(emptyProject)
      load()
    } catch (err) {
      setError(err.response?.data?.error ?? 'Error al crear proyecto')
    } finally {
      setSaving(false)
    }
  }

  const handleDelete = async (id) => {
    if (!confirm('¿Eliminar este proyecto? Se eliminan también sus actividades y presupuestos.')) return
    try {
      await deleteProject(id)
      load()
    } catch (err) {
      setError(err.response?.data?.error ?? 'Error al eliminar')
    }
  }

  return (
    <div>
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-2xl font-bold text-gray-800">Proyectos</h1>
        <button
          onClick={() => setShowProject(true)}
          className="bg-amber-600 hover:bg-amber-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition"
        >
          + Nuevo proyecto
        </button>
      </div>

      <ErrorAlert message={error} />

      {loading ? (
        <p className="text-gray-500 text-center py-12">Cargando...</p>
      ) : (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {projects.map(p => (
            <div key={p.id} className="bg-white rounded-xl shadow p-5 flex flex-col gap-3">
              <div className="flex items-start justify-between">
                <div>
                  <h3 className="font-semibold text-gray-800">{p.name}</h3>
                  <p className="text-xs text-gray-400 mt-0.5">{p.clientName}</p>
                </div>
                <span className={`text-xs font-medium px-2 py-0.5 rounded-full ${STATUS_COLOR[p.status]}`}>
                  {STATUS_LABEL[p.status]}
                </span>
              </div>
              {p.address && <p className="text-sm text-gray-500 truncate">{p.address}</p>}
              <p className="text-xs text-gray-400">{formatDate(p.createdAt)}</p>
              <div className="flex gap-2 mt-auto pt-2 border-t border-gray-100">
                <Link
                  to={`/projects/${p.id}`}
                  className="flex-1 text-center bg-amber-50 hover:bg-amber-100 text-amber-700 text-sm font-medium py-1.5 rounded-lg transition"
                >
                  Ver detalle
                </Link>
                <button
                  onClick={() => handleDelete(p.id)}
                  className="text-red-400 hover:text-red-600 text-sm px-2"
                >
                  Eliminar
                </button>
              </div>
            </div>
          ))}
          {projects.length === 0 && (
            <p className="col-span-3 text-center text-gray-400 py-12">No hay proyectos aún.</p>
          )}
        </div>
      )}

      {showProject && (
        <Modal title="Nuevo proyecto" onClose={() => setShowProject(false)}>
          <form onSubmit={handleCreateProject} className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Nombre del proyecto</label>
              <input required value={form.name} onChange={e => setForm({ ...form, name: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-amber-400" />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Dirección (opcional)</label>
              <input value={form.address} onChange={e => setForm({ ...form, address: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-amber-400" />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Estado</label>
              <select value={form.status} onChange={e => setForm({ ...form, status: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm">
                <option value="Draft">Borrador</option>
                <option value="Active">Activo</option>
                <option value="Completed">Completado</option>
              </select>
            </div>
            <div>
              <div className="flex items-center justify-between mb-1">
                <label className="block text-sm font-medium text-gray-700">Cliente</label>
                <button type="button" onClick={() => setShowClient(true)}
                  className="text-amber-600 hover:text-amber-800 text-xs font-medium">+ Nuevo cliente</button>
              </div>
              <select required value={form.clientId} onChange={e => setForm({ ...form, clientId: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm">
                <option value="">Seleccionar...</option>
                {clients.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
              </select>
            </div>
            <div className="flex justify-end gap-3 pt-2">
              <button type="button" onClick={() => setShowProject(false)}
                className="px-4 py-2 text-sm text-gray-600 hover:text-gray-800">Cancelar</button>
              <button type="submit" disabled={saving}
                className="bg-amber-600 hover:bg-amber-700 text-white px-4 py-2 rounded-lg text-sm font-medium disabled:opacity-50">
                {saving ? 'Guardando...' : 'Crear proyecto'}
              </button>
            </div>
          </form>
        </Modal>
      )}

      {showClient && (
        <Modal title="Nuevo cliente" onClose={() => setShowClient(false)}>
          <form onSubmit={handleCreateClient} className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Nombre</label>
              <input required value={clientForm.name} onChange={e => setClientForm({ ...clientForm, name: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-amber-400" />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Teléfono (opcional)</label>
              <input value={clientForm.phone} onChange={e => setClientForm({ ...clientForm, phone: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-amber-400" />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Email (opcional)</label>
              <input type="email" value={clientForm.email} onChange={e => setClientForm({ ...clientForm, email: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-amber-400" />
            </div>
            <div className="flex justify-end gap-3 pt-2">
              <button type="button" onClick={() => setShowClient(false)}
                className="px-4 py-2 text-sm text-gray-600 hover:text-gray-800">Cancelar</button>
              <button type="submit" disabled={saving}
                className="bg-amber-600 hover:bg-amber-700 text-white px-4 py-2 rounded-lg text-sm font-medium disabled:opacity-50">
                {saving ? 'Guardando...' : 'Crear cliente'}
              </button>
            </div>
          </form>
        </Modal>
      )}
    </div>
  )
}
