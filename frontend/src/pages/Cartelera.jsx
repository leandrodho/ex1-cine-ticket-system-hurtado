import { useEffect, useMemo, useState } from 'react'
import { Link } from 'react-router-dom'
import { getMovies, getShowtimesByDate } from '../services/api'

function Cartelera() {
  const [movies, setMovies] = useState([])
  const [showtimes, setShowtimes] = useState([])
  const [date, setDate] = useState(new Date().toISOString().slice(0, 10))
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    const loadInitialData = async () => {
      try {
        setLoading(true)
        setError('')
        const [moviesData, showtimesData] = await Promise.all([
          getMovies(),
          getShowtimesByDate(date),
        ])
        setMovies(moviesData)
        setShowtimes(showtimesData)
      } catch {
        setError('No fue posible cargar la cartelera.')
      } finally {
        setLoading(false)
      }
    }

    loadInitialData()
  }, [date])

  const movieCountLabel = useMemo(() => {
    if (movies.length === 1) return '1 pelicula disponible'
    return `${movies.length} peliculas disponibles`
  }, [movies.length])

  return (
    <main className="page">
      <header className="page-header">
        <h1>Cartelera</h1>
        <p>{movieCountLabel}</p>
      </header>

      <section className="card">
        <label htmlFor="date" className="label">
          Filtrar funciones por fecha
        </label>
        <input
          id="date"
          type="date"
          value={date}
          onChange={(e) => setDate(e.target.value)}
          className="input"
        />
      </section>

      {loading && <p>Cargando informacion...</p>}
      {error && <p className="error">{error}</p>}

      {!loading && !error && (
        <>
          <section className="card">
            <h2>Peliculas</h2>
            {movies.length === 0 ? (
              <p>No hay peliculas para mostrar.</p>
            ) : (
              <ul className="list">
                {movies.map((movie) => (
                  <li key={movie.id} className="list-item">
                    <strong>{movie.title}</strong>
                    <span>
                      Duracion: {movie.duration ? String(movie.duration) : 'N/A'}
                    </span>
                    <span>
                      Estreno:{' '}
                      {movie.releaseDate
                        ? new Date(movie.releaseDate).toLocaleDateString()
                        : 'N/A'}
                    </span>
                  </li>
                ))}
              </ul>
            )}
          </section>

          <section className="card">
            <h2>Funciones del dia</h2>
            {showtimes.length === 0 ? (
              <p>No hay funciones para la fecha seleccionada.</p>
            ) : (
              <ul className="list">
                {showtimes.map((showtime) => (
                  <li key={showtime.id} className="list-item">
                    <strong>{showtime.movieTitle || 'Pelicula sin titulo'}</strong>
                    <span>
                      {new Date(showtime.startTime).toLocaleString()} -{' '}
                      {new Date(showtime.endTime).toLocaleTimeString()}
                    </span>
                    <Link
                      to={`/showtimes/${showtime.id}/seats`}
                      className="button-link"
                    >
                      Seleccionar asiento
                    </Link>
                  </li>
                ))}
              </ul>
            )}
          </section>
        </>
      )}
    </main>
  )
}

export default Cartelera
