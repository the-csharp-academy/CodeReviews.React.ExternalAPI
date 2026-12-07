import { Link } from 'react-router'
import SearchBar from './searchBar'

export default function Header() {
    return <div className="flex items-center justify-end px-6 py-2 gap-2 border-b border-gray-300">
        <SearchBar />
        <Link to="/movies">
            <img src="/home-icon.svg" alt="Home" className="w-18 h-18" />
        </Link>
    </div>
}