import HomePage from "./pages/homePage"
import MovieDetailPage from "./pages/movieDetailPage"
import { Routes, Route } from 'react-router'

export default function App() {
  return (
    <Routes>
      <Route path="/movies" element={<HomePage />} />
      <Route path="/movies/:title" element={<MovieDetailPage />} />
    </Routes>
  )
}