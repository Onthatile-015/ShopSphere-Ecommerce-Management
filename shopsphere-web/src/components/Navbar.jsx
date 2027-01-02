import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

export default function Navbar() {
  const { user, isAdmin, logout } = useAuth()
  const navigate = useNavigate()

  const handleLogout = () => {
    logout()
    navigate('/')
  }

  return (
    <header className="bg-white shadow-sm">
      <nav className="max-w-6xl mx-auto flex items-center justify-between px-4 py-3">
        <Link to="/" className="text-xl font-bold text-indigo-600">
          ShopSphere
        </Link>

        <div className="flex items-center gap-4 text-sm">
          {isAdmin && (
            <span className="bg-indigo-100 text-indigo-700 rounded px-2 py-1 font-medium">
              Admin
            </span>
          )}

          {user ? (
            <>
              <span className="text-slate-600 hidden sm:inline">{user.fullName}</span>
              <button
                onClick={handleLogout}
                className="bg-slate-800 text-white rounded px-3 py-1.5"

              >
                Log out
              </button>
            </>
          ) : (
            <>
              <Link to="/login" className="text-slate-700 hover:text-indigo-600">
                Log in
              </Link>
              <Link
                to="/register"
                className="bg-indigo-600 text-white rounded px-3 py-1.5 hover:bg-indigo-700"
              >
                Register
              </Link>
            </>
          )}
        </div>
      </nav>
    </header>
  )
}