import { Link } from 'react-router'
import type { Movie } from '../types/movie'

export default function MovieList({ movies }: { movies: Movie[] }) {
    return (
        <div className="mx-auto w-full max-w-5xl px-8 py-6">
            <ul className="grid grid-cols-4 gap-6">
            {movies.map(m => {
                return (
                    <li key={m.title} className="flex flex-col items-center justify-center rounded border bg-black/15">
                        <Link to={`/movies/${encodeURIComponent(m.title)}`} className="flex flex-col items-center justify-center gap-2 p-4">
                            <h2 className="text-center font-semibold">{m.title}</h2>
                            <img src={m.imageUrl} alt={m.title} className="w-32 h-48 object-cover" />
                        </Link>
                    </li>
                )
            })}
            </ul>
        </div>
    )
}