import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import Cartelera from './pages/Cartelera'
import SeleccionAsientos from './pages/SeleccionAsientos'
import './App.css'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Cartelera />} />
        <Route path="/showtimes/:showtimeId/seats" element={<SeleccionAsientos />} />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App
