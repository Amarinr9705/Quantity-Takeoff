import { useEffect, useState, useCallback } from 'react'
import { useParams, Link } from 'react-router-dom'
import { getProject, updateProject, getProjectActivities, generateBudget, getBudget } from '../../api/projects'
import { getActivities } from '../../api/activities'
import { addActivity, deleteActivity } from '../../api/projectActivities'
import { formatCOP, formatDate } from '../../utils/format'
import Modal from '../../components/Modal'
import ErrorAlert from '../../components/ErrorAlert'

const STATUS_LABEL = { Draft: 'Borrador', Active: 'Activo', Completed: 'Completado' }

// Máquina de estados del proyecto: cada estado ofrece su única transición válida.
// Debe coincidir con las reglas del backend (ProjectService.ValidateStatusTransition).
const STATUS_TRANSITION = {
  Draft: { next: 'Active', label: 'Activar proyecto' },
  Active: { next: 'Completed', label: 'Marcar como completado' },
  Completed: { next: 'Active', label: 'Reactivar proyecto' },
}

export default function ProjectDetailPage() {
  const { id } = useParams()
  const [project, setProject] = useState(null)
  const [activities, setActivities] = useState([])
  const [catalog, setCatalog] = useState([])
  const [budget, setBudget] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [showAdd, setShowAdd] = useState(false)
  const [addForm, setAddForm] = useState({ activityId: '', quantity: '', notes: '' })
  const [saving, setSaving] = useState(false)
  const [generating, setGenerating] = useState(false)
  const [changingStatus, setChangingStatus] = useState(false)

  const loadAll = useCallback(async () => {
    setLoading(true)
    setError('')
    try {
      const [proj, acts, cat] = await Promise.all([
        getProject(id),
        getProjectActivities(id),
        getActivities(),
      ])
      setProject(proj)
      setActivities(acts)
      setCatalog(cat)
      try { setBudget(await getBudget(id)) } catch { /* no budget yet */ }
    } catch {
      setError('Error al cargar el proyecto')
    } finally {
      setLoading(false)
    }
  }, [id])

  useEffect(() => { loadAll() }, [loadAll])

  const handleAddActivity = async (e) => {
    e.preventDefault()
    setSaving(true)
    setError('')
    try {
      await addActivity({
        projectId: parseInt(id),
        activityId: parseInt(addForm.activityId),
        quantity: parseFloat(addForm.quantity),
        notes: addForm.notes || null,
      })
      setShowAdd(false)
      setAddForm({ activityId: '', quantity: '', notes: '' })
      loadAll()
    } catch (err) {
      setError(err.response?.data?.error ?? 'Error al agregar actividad')
    } finally {
      setSaving(false)
    }
  }

  const handleDelete = async (paId) => {
    if (!confirm('¿Quitar esta actividad del proyecto?')) return
    try {
      await deleteActivity(paId)
      loadAll()
    } catch (err) {
      setError(err.response?.data?.error ?? 'Error al eliminar')
    }
  }

  const handleGenerateBudget = async () => {
    setGenerating(true)
    setError('')
    try {
      const result = await generateBudget(id)
      setBudget(result)
    } catch (err) {
      setError(err.response?.data?.error ?? 'Error al generar presupuesto')
    } finally {
      setGenerating(false)
    }
  }

  const handleChangeStatus = async (nextStatus) => {
    setChangingStatus(true)
    setError('')
    try {
      const updated = await updateProject(id, {
        name: project.name,
        address: project.address,
        status: nextStatus,
        clientId: project.clientId,
      })
      setProject(updated)
    } catch (err) {
      setError(err.response?.data?.error ?? 'Error al cambiar el estado')
    } finally {
      setChangingStatus(false)
    }
  }

  if (loading) return <p className="text-gray-500 text-center py-16">Cargando...</p>
  if (!project) return <p className="text-red-500 text-center py-16">Proyecto no encontrado</p>

  const usedActivityIds = new Set(activities.map(a => a.activityId))
  const availableCatalog = catalog.filter(a => !usedActivityIds.has(a.id))

  let selectedUnit = availableCatalog.find(a => a.id === parseInt(addForm.activityId))?.unit || ''

  const catalogByChapter = availableCatalog.reduce((groups, activity) => {
    const group = groups.get(activity.chapterId) ?? { chapterName: activity.chapterName, items: [] }
    group.items.push(activity)
    groups.set(activity.chapterId, group)
    return groups
  }, new Map())

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between gap-3">
        <div className="flex items-center gap-3">
          <Link to="/" className="text-amber-600 hover:text-amber-800 text-sm">← Proyectos</Link>
          <span className="text-gray-300">/</span>
          <h1 className="text-2xl font-bold text-gray-800">{project.name}</h1>
        </div>
        {STATUS_TRANSITION[project.status] && (
          <button
            onClick={() => handleChangeStatus(STATUS_TRANSITION[project.status].next)}
            disabled={changingStatus}
            className="bg-amber-600 hover:bg-amber-700 text-white px-4 py-1.5 rounded-lg text-sm font-medium transition disabled:opacity-50"
          >
            {changingStatus ? 'Cambiando...' : STATUS_TRANSITION[project.status].label}
          </button>
        )}
      </div>

      <ErrorAlert message={error} />

      <div className="grid md:grid-cols-3 gap-4 text-sm">
        <InfoCard label="Cliente" value={project.clientName} />
        <InfoCard label="Estado" value={STATUS_LABEL[project.status] ?? project.status} />
        <InfoCard label="Creado" value={formatDate(project.createdAt)} />
        {project.address && <InfoCard label="Dirección" value={project.address} />}
      </div>

      <section>
        <div className="flex items-center justify-between mb-3">
          <h2 className="text-lg font-semibold text-gray-700">Cantidades de obra</h2>
          <button
            onClick={() => setShowAdd(true)}
            className="bg-amber-600 hover:bg-amber-700 text-white px-3 py-1.5 rounded-lg text-sm font-medium transition"
          >
            + Agregar actividad
          </button>
        </div>

        <div className="bg-white rounded-xl shadow overflow-hidden">
          <table className="w-full text-sm">
            <thead className="bg-gray-50 text-gray-600 text-xs uppercase tracking-wide">
              <tr>
                <th className="px-4 py-3 text-left">Actividad</th>
                <th className="px-4 py-3 text-left">Capítulo</th>
                <th className="px-4 py-3 text-left">Unidad</th>
                <th className="px-4 py-3 text-right">Cantidad</th>
                <th className="px-4 py-3 text-left">Notas</th>
                <th className="px-4 py-3"></th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {activities.map(a => (
                <tr key={a.id} className="hover:bg-gray-50">
                  <td className="px-4 py-3 font-medium text-gray-800">{a.activityName}</td>
                  <td className="px-4 py-3 text-gray-500">{a.chapterName}</td>
                  <td className="px-4 py-3 text-gray-500">{a.unit}</td>
                  <td className="px-4 py-3 text-right font-mono">{a.quantity}</td>
                  <td className="px-4 py-3 text-gray-400 text-xs">{a.notes ?? '—'}</td>
                  <td className="px-4 py-3 text-right">
                    <button onClick={() => handleDelete(a.id)}
                      className="text-red-400 hover:text-red-600 text-xs font-medium">Quitar</button>
                  </td>
                </tr>
              ))}
              {activities.length === 0 && (
                <tr><td colSpan={6} className="px-4 py-8 text-center text-gray-400">Sin actividades</td></tr>
              )}
            </tbody>
          </table>
        </div>
      </section>

      <section>
        <div className="flex items-center justify-between mb-3">
          <h2 className="text-lg font-semibold text-gray-700">Presupuesto</h2>
          <button
            onClick={handleGenerateBudget}
            disabled={generating || activities.length === 0}
            className="bg-green-600 hover:bg-green-700 text-white px-4 py-1.5 rounded-lg text-sm font-medium disabled:opacity-50 transition"
          >
            {generating ? 'Calculando...' : 'Generar / Recalcular'}
          </button>
        </div>

        {budget ? <BudgetDisplay budget={budget} /> : (
          <p className="text-gray-400 text-sm bg-white rounded-xl shadow px-6 py-8 text-center">
            Aún no hay presupuesto. Agregá actividades y hacé clic en &ldquo;Generar&rdquo;.
          </p>
        )}
      </section>

      {showAdd && (
        <Modal title="Agregar actividad" onClose={() => setShowAdd(false)}>
          <form onSubmit={handleAddActivity} className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Actividad</label>
              <select required value={addForm.activityId} onChange={e => setAddForm({ ...addForm, activityId: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm">
                <option value="">Seleccionar...</option>
                {[...catalogByChapter].map(([chapterId, group]) => (
                  <optgroup key={chapterId} label={group.chapterName}>
                    {group.items.map(a => (
                      <option key={a.id} value={a.id}>{a.name} ({a.unit})</option>
                    ))}
                  </optgroup>
                ))}
              </select>
              {availableCatalog.length === 0 && (
                <p className="text-xs text-gray-400 mt-1">Todas las actividades ya están agregadas.</p>
              )}
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Cantidad {selectedUnit && `(${selectedUnit})`}</label>
              <input required type="number" min="1" step="any" value={addForm.quantity}
                onChange={e => setAddForm({ ...addForm, quantity: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-amber-400" />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Notas (opcional)</label>
              <input value={addForm.notes} onChange={e => setAddForm({ ...addForm, notes: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-amber-400" />
            </div>
            <div className="flex justify-end gap-3 pt-2">
              <button type="button" onClick={() => setShowAdd(false)}
                className="px-4 py-2 text-sm text-gray-600 hover:text-gray-800">Cancelar</button>
              <button type="submit" disabled={saving || availableCatalog.length === 0}
                className="bg-amber-600 hover:bg-amber-700 text-white px-4 py-2 rounded-lg text-sm font-medium disabled:opacity-50">
                {saving ? 'Guardando...' : 'Agregar'}
              </button>
            </div>
          </form>
        </Modal>
      )}
    </div>
  )
}

function InfoCard({ label, value }) {
  return (
    <div className="bg-white rounded-xl shadow px-4 py-3">
      <p className="text-xs text-gray-400 uppercase tracking-wide mb-0.5">{label}</p>
      <p className="font-medium text-gray-800">{value}</p>
    </div>
  )
}

function BudgetDisplay({ budget }) {
  return (
    <div className="bg-white rounded-xl shadow overflow-hidden">
      <div className="px-6 py-4 bg-green-50 border-b border-green-100 flex items-center justify-between">
        <span className="font-semibold text-green-800">Total presupuestado</span>
        <span className="text-2xl font-bold text-green-700">{formatCOP(budget.total)}</span>
      </div>
      <div className="divide-y divide-gray-100">
        {budget.activities?.map((act, i) => (
          <div key={i} className="px-6 py-4">
            <div className="flex items-center justify-between mb-2">
              <div>
                <p className="font-medium text-gray-800">{act.activityName}</p>
                <p className="text-xs text-gray-400">{act.chapterName} · {act.quantity} {act.unit}</p>
              </div>
              <span className="font-semibold text-gray-700">{formatCOP(act.subtotal)}</span>
            </div>
            {act.materials?.length > 0 && (
              <div className="ml-4 mt-1 space-y-1">
                {act.materials.map((m, j) => (
                  <div key={j} className="flex items-center justify-between text-xs text-gray-500">
                    <span>{m.materialName} ({m.quantity} {m.unit})</span>
                    <span>{formatCOP(m.subtotal)}</span>
                  </div>
                ))}
              </div>
            )}
          </div>
        ))}
      </div>
      {budget.materialTotals?.length > 0 && (
        <div className="px-6 py-4 border-t border-gray-200 bg-gray-50">
          <p className="text-xs font-semibold text-gray-500 uppercase tracking-wide mb-2">Resumen de materiales</p>
          <div className="space-y-1">
            {budget.materialTotals.map((mt, i) => (
              <div key={i} className="flex items-center justify-between text-sm">
                <span className="text-gray-700">{mt.materialName} <span className="text-gray-400">({mt.quantity} {mt.unit})</span></span>
                <span className="font-medium text-gray-800">{formatCOP(mt.subtotal)}</span>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  )
}
