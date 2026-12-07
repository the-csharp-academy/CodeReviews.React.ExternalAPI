import { useEffect, useState } from 'react'
import { useParams } from 'react-router'
import { getMovieByTitle } from '../api/movies'
import { getTmdbInfo } from '../api/tmdb'
import type { Movie } from '../types/movie'
import type { TmdbMovie } from '../types/tmdbMovie'
import { ErrorMessage } from '../components/ErrorMessage'

export default function movieDetailPage() {
    const { title } = useParams<{ title: string }>()
    const [movie, setMovie] = useState<Movie | null>(null)
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState<string | null>(null)
    const [tmdbInfo, setTmdbInfo] = useState<TmdbMovie | null>(null)
    const [tmdbLoading, setTmdbLoading] = useState(true)
    const [tmdbError, setTmdbError] = useState<string | null>(null)

    useEffect(() => {
        if (!title) return
        let ignore = false

        async function load() {
            try {
                setLoading(true)
                setError(null)
                const data = await getMovieByTitle(title!)
                if (!ignore) setMovie(data)
            } catch (err) {
                if (!ignore) setError(err instanceof Error ? err.message : 'Something went wrong')
            } finally {
                if (!ignore) setLoading(false)
            }
        }

        load()

        return () => {
            ignore = true
        }
    }, [title])

    useEffect(() => {
        if (!movie) return
        let ignore = false

        async function loadTmdbInfo() {
            try {
                setTmdbLoading(true)
                setTmdbError(null)
                const data = await getTmdbInfo(movie!.tmdbId)
                if (!ignore) setTmdbInfo(data)
            } catch (err) {
                if (!ignore) setTmdbError(err instanceof Error ? err.message : 'Something went wrong')
            } finally {
                if (!ignore) setTmdbLoading(false)
            }
        }

        loadTmdbInfo()
    }, [movie])

    if (loading) return <div className="flex items-center justify-center text-black-500 text-xl py-20">Loading...</div>
    if (error) return <ErrorMessage message={error} />
    if (!movie) return <ErrorMessage message="Movie not found" />

    return (
        <div className="flex items-center justify-center py-10">
            <img src={movie.imageUrl} alt={movie.title} className="max-w-sm max-h-sm" />
            <div className="flex flex-col gap-6 px-6">
                {tmdbLoading && <div>Loading TMDB info...</div>}
                {tmdbError && <div className="flex flex-col gap-6 px-6">
                    <h1 className="text-2xl font-bold">{movie.title}</h1>
                    <ErrorMessage message={tmdbError} />
                    </div>}
                {tmdbInfo && <div className="flex flex-col gap-6 px-6 w-fit max-w-sm break-words">
                        <h1 className="text-2xl font-bold">{movie.title}</h1>
                        <p><strong className="text-xl"><span className="text-blue-500">TMDB</span> <span className="text-yellow-500">Rating:</span></strong> {tmdbInfo.rating}</p>
                        <p><strong className="text-xl">Description:</strong> {tmdbInfo.description}</p>
                    </div>}
            </div>
        </div>
    )
}