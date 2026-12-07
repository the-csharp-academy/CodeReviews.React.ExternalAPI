import { useState } from 'react'
import { useNavigate } from 'react-router'

export default function SearchBar(){
    const [search, setSearch] = useState<string | undefined>(undefined)
    const navigate = useNavigate()

    const executeSearch = () => {
        if (!search) navigate('/movies')
        navigate(`/movies?search=${search}`)
    }

    return (
        <input type="search" value={search} onChange={(e) => setSearch(e.target.value)} onKeyDown={(e) => e.key === 'Enter' && executeSearch()} placeholder="Search for a movie..." className="border border-gray-300 rounded px-2 py-1" />
    )
}