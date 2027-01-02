import { Outlet, Route, Routes } from 'react-router-dom'
import Navbar from './components/Navbar'
import Login from './pages/Login'
import Register from './pages/Register'
import { useAuth } from './context/AuthContext'

function Layout() {
  return (
    <div className="min-h-screen bg-slate-100">
      <Navbar />
      <main className="max-w-6xl mx-auto p-4">
        <Outlet />
      </main>
    </div>
  )
}

function Home() {
  const { user } = useAuth()

  return (
    <div className="py-10 text-center">
      <h1 className="text-3xl font-bold text-slate-800">
        {user ? `Welcome back, ${user.fullName}` : 'Welcome to ShopSphere'}
      </h1>
      <p className="text-slate-500 mt-2">The product catalogue is coming next.</p>
    </div>
  )
}

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route path="/" element={<Home />} />
      </Route>
      <Route path="/login" element={<Login />} />
      <Route path="/register" element={<Register />} />
    </Routes>
  )
}