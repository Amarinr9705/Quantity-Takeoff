import { useEffect, useState } from 'react'
import { getMaterials, createMaterial, updatePrice, deleteMaterial } from '../../api/materials'
import { formatCOP } from '../../utils/format'
import Modal from '../../components/Modal'
import ErrorAlert from '../../components/ErrorAlert'

const UNITS = ['M2', 'ML', 'M3', 'Und', 'Kg', 'Bulto']
const CATEGORIES = ['Cemento', 'Agregados', 'Acero', 'Ceramica', 'Tuberia', 'Electrico', 'Madera', 'Pintura', 'Otro']

const empty = { name: '', unit: 'Und', category: 'Otro', unitPrice: '' }

export default function MaterialsPage() {
  const [materials, setMaterials] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [showCreate, setShowCreate] = useState(false)
  const [form, setForm] = useState(empty)
  const [saving, setSaving] = useState(false)
  const [editPrice, setEditPrice] = useState(null)
  const [newPrice, setNewPrice] = useState('')
  const [search, setSearch] = useState('')

  const load = () => getMaterials().then(setMaterials).catch(() => setError('No se pudo cargar los materiales')).finally(() => setLoading(false))

  useEffect(() => { load() }, [])

  const handleCreate = async (e) => {
    e.preventDefault()
    setSaving(true)
    setError('')
    try {
      await createMaterial({ ...form, unitPrice: parseFloat(form.unitPrice) })
      setShowCreate(false)
      setForm(empty)
      load()
    } catch (err) {
      setError(err.response?.data?.error ?? 'Error al crear material')
    } finally {
      setSaving(false)
    }
  }

  const handleUpdatePrice = async (e) => {
    e.preventDefault()
    setSaving(true)
    try {
      await updatePrice(editPrice.id, parseFloat(newPrice))
      setEditPrice(null)
      load()
    } catch (err) {
      setError(err.response?.data?.error ?? 'Error al actualizar precio')
    } finally {
      setSaving(false)
    }
  }

  const handleDelete = async (id) => {
    if (!confirm('¿Eliminar este material?')) return
    try {
      await deleteMaterial(id)
      load()
    } catch (err) {
      setError(err.response?.data?.error ?? 'No se puede eliminar (puede estar en uso)')
    }
  }

  const filtered = materials.filter(m =>
    m.name.toLowerCase().includes(search.toLowerCase()) ||
    m.category.toLowerCase().includes(search.toLowerCase())
  )

  return (
    <div>
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-2xl font-bold text-gray-800">Materiales</h1>
        <button
          onClick={() => setShowCreate(true)}
          className="bg-amber-600 hover:bg-amber-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition"
        >
          + Nuevo material
        </button>
      </div>

      <ErrorAlert message={error} />

      <input
        type="text"
        placeholder="Buscar por nombre o categoría..."
        value={search}
        onChange={e => setSearch(e.target.value)}
        className="mb-4 w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-amber-400"
      />

      {loading ? (
        <p className="text-gray-500 text-center py-12">Cargando...</p>
      ) : (
        <div className="bg-white rounded-xl shadow overflow-hidden">
          <table className="w-full text-sm">
            <thead className="bg-gray-50 text-gray-600 text-xs uppercase tracking-wide">
              <tr>
                <th className="px-4 py-3 text-left">Nombre</th>
                <th className="px-4 py-3 text-left">Categoría</th>
                <th className="px-4 py-3 text-left">Unidad</th>
                <th className="px-4 py-3 text-right">Precio unit.</th>
                <th className="px-4 py-3"></th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {filtered.map(m => (
                <tr key={m.id} className="hover:bg-gray-50">
                  <td className="px-4 py-3 font-medium text-gray-800">{m.name}</td>
                  <td className="px-4 py-3 text-gray-500">{m.category}</td>
                  <td className="px-4 py-3 text-gray-500">{m.unit}</td>
                  <td className="px-4 py-3 text-right font-mono text-gray-800">{formatCOP(m.unitPrice)}</td>
                  <td className="px-4 py-3 text-right space-x-2">
                    <button
                      onClick={() => { setEditPrice(m); setNewPrice(String(m.unitPrice)) }}
                      className="text-amber-600 hover:text-amber-800 text-xs font-medium"
                    >
                      Precio
                    </button>
                    <button
                      onClick={() => handleDelete(m.id)}
                      className="text-red-500 hover:text-red-700 text-xs font-medium"
                    >
                      Eliminar
                    </button>
                  </td>
                </tr>
              ))}
              {filtered.length === 0 && (
                <tr><td colSpan={5} className="px-4 py-8 text-center text-gray-400">Sin resultados</td></tr>
              )}
            </tbody>
          </table>
        </div>
      )}

      {showCreate && (
        <Modal title="Nuevo material" onClose={() => setShowCreate(false)}>
          <form onSubmit={handleCreate} className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Nombre</label>
              <input
                required
                value={form.name}
                onChange={e => setForm({ ...form, name: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-amber-400"
              />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Unidad</label>
                <select value={form.unit} onChange={e => setForm({ ...form, unit: e.target.value })}
                  className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm">
                  {UNITS.map(u => <option key={u}>{u}</option>)}
                </select>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Categoría</label>
                <select value={form.category} onChange={e => setForm({ ...form, category: e.target.value })}
                  className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm">
                  {CATEGORIES.map(c => <option key={c}>{c}</option>)}
                </select>
              </div>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Precio unitario (COP)</label>
              <input
                required
                type="number"
                min="0"
                step="1"
                value={form.unitPrice}
                onChange={e => setForm({ ...form, unitPrice: e.target.value })}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-amber-400"
              />
            </div>
            <div className="flex justify-end gap-3 pt-2">
              <button type="button" onClick={() => setShowCreate(false)}
                className="px-4 py-2 text-sm text-gray-600 hover:text-gray-800">Cancelar</button>
              <button type="submit" disabled={saving}
                className="bg-amber-600 hover:bg-amber-700 text-white px-4 py-2 rounded-lg text-sm font-medium disabled:opacity-50">
                {saving ? 'Guardando...' : 'Guardar'}
              </button>
            </div>
          </form>
        </Modal>
      )}

      {editPrice && (
        <Modal title={`Actualizar precio — ${editPrice.name}`} onClose={() => setEditPrice(null)}>
          <form onSubmit={handleUpdatePrice} className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Nuevo precio unitario (COP)</label>
              <input
                required
                type="number"
                min="0"
                step="1"
                value={newPrice}
                onChange={e => setNewPrice(e.target.value)}
                className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-amber-400"
              />
            </div>
            <div className="flex justify-end gap-3 pt-2">
              <button type="button" onClick={() => setEditPrice(null)}
                className="px-4 py-2 text-sm text-gray-600 hover:text-gray-800">Cancelar</button>
              <button type="submit" disabled={saving}
                className="bg-amber-600 hover:bg-amber-700 text-white px-4 py-2 rounded-lg text-sm font-medium disabled:opacity-50">
                {saving ? 'Guardando...' : 'Actualizar'}
              </button>
            </div>
          </form>
        </Modal>
      )}
    </div>
  )
}
