import { useEffect, useState } from 'react'

// URL base de la API REST del Backend Spring Boot
const API_URL = 'http://localhost:8080/api/empleados'

function App() {
  const [empleados, setEmpleados] = useState([])
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState(null)

  // Obtiene la lista de empleados desde la API REST del backend
  const cargarEmpleados = () => {
    setCargando(true)
    setError(null)
    fetch(API_URL)
      .then((res) => {
        if (!res.ok) throw new Error('No se pudo conectar con la API (' + res.status + ')')
        return res.json()
      })
      .then((data) => {
        setEmpleados(data)
        setCargando(false)
      })
      .catch((err) => {
        setError(err.message)
        setCargando(false)
      })
  }

  useEffect(() => {
    cargarEmpleados()
  }, [])

  return (
    <div className="contenedor">
      <header>
        <h1>TEMPUS SAC</h1>
        <p>Listado de empleados (solo visualización vía API REST)</p>
      </header>

      <button className="btn" onClick={cargarEmpleados}>Actualizar</button>

      {cargando && <p>Cargando empleados...</p>}

      {error && (
        <div className="error">
          <strong>Error:</strong> {error}
          <br />
          Asegúrese de que el backend Spring Boot esté ejecutándose en http://localhost:8080
        </div>
      )}

      {!cargando && !error && (
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Nombres</th>
              <th>Apellidos</th>
              <th>Correo</th>
              <th>Área</th>
            </tr>
          </thead>
          <tbody>
            {empleados.length === 0 ? (
              <tr>
                <td colSpan="5" style={{ textAlign: 'center' }}>No hay empleados registrados</td>
              </tr>
            ) : (
              empleados.map((e) => (
                <tr key={e.id}>
                  <td>{e.id}</td>
                  <td>{e.nombres}</td>
                  <td>{e.apellidos}</td>
                  <td>{e.correo}</td>
                  <td>{e.area}</td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      )}
    </div>
  )
}

export default App
