import { createContext, useContext, useState } from 'react'

const AuthContext = createContext(null)
const STORAGE_KEY = 'shopsphere_auth'

function loadSaved() {
  try {
    const saved = JSON.parse(localStorage.getItem(STORAGE_KEY))
    if (saved && new Date(saved.expiresAt) > new Date()) return saved
  } catch {
    // ignore corrupted data
  }
  return null
}

export function AuthProvider({ children }) {
  const [auth, setAuth] = useState(loadSaved)

  const login = (response) => {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(response))
    setAuth(response)
  }

  const logout = () => {
    localStorage.removeItem(STORAGE_KEY)
    setAuth(null)
  }

  return (
    <AuthContext.Provider
      value={{
        token: auth?.token ?? null,

        user: auth,
        isAdmin: auth?.role === 'Admin',
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  )
}

// eslint-disable-next-line react-refresh/only-export-components
export function useAuth() {
  return useContext(AuthContext)
}