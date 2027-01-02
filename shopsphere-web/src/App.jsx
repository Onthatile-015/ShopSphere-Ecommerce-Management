import { Link, Route, Routes } from 'react-router-dom'
import Login from './pages/Login'
import { useAuth } from './context/AuthContext'

function Home() {
  const { user, logout } = useAuth()

  return (
    <div className="min-h-screen bg-slate-100 flex flex-col items-center justify-center gap-4">
      <h1 className="text-4xl font-bold text-indigo-600">ShopSphere</h1>
      {user ? (
        <>
          <p>Welcome, {user.fullName} ({user.role})</p>
          <button onClick={logout} className="bg-slate-800 text-white rounded px-4 py-2">
            Log out
          </button>
        </>
      ) : (
        <Link to="/login" className="bg-indigo-600 text-white rounded px-4 py-2">
          Log in
        </Link>
      )}
    </div>
  )
}

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<Home />} />
      <Route path="/login" element={<Login />} />
    </Routes>
  )
}