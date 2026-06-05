import { NavLink } from 'react-router-dom'

const links = [
  { to: '/', label: 'Proyectos' },
  { to: '/materials', label: 'Materiales' },
]

export default function Navbar() {
  return (
    <nav className="bg-amber-700 text-white px-6 py-3 flex items-center gap-6 shadow">
      <span className="font-bold text-lg tracking-tight">ConstruBudget</span>
      <div className="flex gap-4 ml-4">
        {links.map(({ to, label }) => (
          <NavLink
            key={to}
            to={to}
            end
            className={({ isActive }) =>
              `text-sm font-medium px-3 py-1 rounded transition ${
                isActive ? 'bg-white text-amber-800' : 'hover:bg-amber-600'
              }`
            }
          >
            {label}
          </NavLink>
        ))}
      </div>
    </nav>
  )
}
