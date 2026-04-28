import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { getSeatsByShowtime, purchaseTicket } from '../services/api'

function SeleccionAsientos() {
  const { showtimeId } = useParams()
  const [seats, setSeats] = useState([])
  const [selectedSeatId, setSelectedSeatId] = useState('')
  const [userId, setUserId] = useState('')
  const [price, setPrice] = useState('10')
  const [loading, setLoading] = useState(true)
  const [processing, setProcessing] = useState(false)
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')

  useEffect(() => {
    const loadSeats = async () => {
      try {
        setLoading(true)
        setError('')
        const data = await getSeatsByShowtime(showtimeId)
        setSeats(data)
      } catch {
        setError('No fue posible cargar los asientos.')
      } finally {
        setLoading(false)
      }
    }

    loadSeats()
  }, [showtimeId])

  const handlePurchase = async (e) => {
    e.preventDefault()
    setMessage('')
    setError('')

    if (!selectedSeatId) {
      setError('Selecciona un asiento.')
      return
    }

    if (!userId) {
      setError('Ingresa un UserId valido (GUID).')
      return
    }

    try {
      setProcessing(true)
      const ticket = await purchaseTicket({
        userId,
        showtimeId,
        seatId: selectedSeatId,
        price: Number(price),
      })

      setMessage(`Compra realizada. Ticket ID: ${ticket.id}`)

      // Refrescar disponibilidad luego de comprar
      const refreshedSeats = await getSeatsByShowtime(showtimeId)
      setSeats(refreshedSeats)
      setSelectedSeatId('')
    } catch {
      setError('No se pudo completar la compra. Verifica disponibilidad y datos.')
    } finally {
      setProcessing(false)
    }
  }

  return (
    <main className="page">
      <header className="page-header">
        <h1>Seleccion de Asientos</h1>
        <p>Funcion: {showtimeId}</p>
      </header>

      <Link to="/" className="button-link secondary">
        Volver a cartelera
      </Link>

      {loading && <p>Cargando asientos...</p>}
      {error && <p className="error">{error}</p>}
      {message && <p className="success">{message}</p>}

      {!loading && !error && (
        <section className="card">
          <h2>Asientos disponibles</h2>
          {seats.length === 0 ? (
            <p>No hay asientos para esta funcion.</p>
          ) : (
            <div className="seat-grid">
              {seats.map((seat) => {
                const isSelected = selectedSeatId === seat.id
                const disabled = !seat.isAvailable

                return (
                  <button
                    key={seat.id}
                    type="button"
                    className={`seat ${isSelected ? 'selected' : ''}`}
                    disabled={disabled}
                    onClick={() => setSelectedSeatId(seat.id)}
                  >
                    {seat.row}-{seat.number}
                  </button>
                )
              })}
            </div>
          )}
        </section>
      )}

      <section className="card">
        <h2>Comprar ticket</h2>
        <form onSubmit={handlePurchase} className="form">
          <label htmlFor="userId" className="label">
            UserId (GUID)
          </label>
          <input
            id="userId"
            type="text"
            className="input"
            placeholder="00000000-0000-0000-0000-000000000000"
            value={userId}
            onChange={(e) => setUserId(e.target.value)}
            required
          />

          <label htmlFor="price" className="label">
            Precio
          </label>
          <input
            id="price"
            type="number"
            min="0"
            step="0.01"
            className="input"
            value={price}
            onChange={(e) => setPrice(e.target.value)}
            required
          />

          <button type="submit" className="button-link" disabled={processing}>
            {processing ? 'Procesando...' : 'Confirmar compra'}
          </button>
        </form>
      </section>
    </main>
  )
}

export default SeleccionAsientos
