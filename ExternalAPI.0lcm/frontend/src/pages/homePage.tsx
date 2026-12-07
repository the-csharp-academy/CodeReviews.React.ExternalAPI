import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router'
import { getMovies } from '../api/movies'
import type { Movie } from '../types/movie'
import MovieList from "../components/MovieList";
import PaginationButtons from "../components/PaginationButtons";
import { MovieListSkeleton } from '../components/MovieListSkeleton';
import { ErrorMessage } from '../components/ErrorMessage'

export default function homePage() {
    const [searchParams] = useSearchParams()
    const searchTerm = searchParams.get('search') || ''
    const [pageNumber, setPageNumber] = useState(1)
    const [totalPages, setTotalPages] = useState<number | undefined>(undefined)
    const [movies, setMovies] = useState<Movie[]>([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState<string | null>(null)

    useEffect(() => {
        let ignore = false

        async function load(){
            try {
                setLoading(true)
                setError(null)
                const response = await getMovies({ PageNumber: pageNumber, PageSize: 12, SearchTerm: searchTerm })
                if (!ignore) {
                    setMovies(response.data)
                    setTotalPages(response.totalPages)
                }
            } catch (err) {
                if (!ignore) setError(err instanceof Error ? err.message : 'Something went wrong')
            } finally {
                if (!ignore) setLoading(false)
            }
        }

        load()
        return () => { ignore = true }
    }, [pageNumber, searchTerm])

    const handleLastPage = () => {
        setPageNumber(pageNumber <= 1 ? 1 : pageNumber - 1)
    }

    const handleNextPage = () => {
        setPageNumber(pageNumber >= totalPages! ? totalPages! : pageNumber + 1)
    }

    if (error) return <ErrorMessage message={error} fullPage={true} />

    return (
        <div className="flex flex-col">
            {loading ? <MovieListSkeleton /> : <MovieList movies={movies} />}
            <PaginationButtons onLastPage={handleLastPage} onNextPage={handleNextPage} />
            <p className="p-6 text-center">Page {pageNumber} of {totalPages}</p>
        </div>
    )
}