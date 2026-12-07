import { Skeleton } from './Skeleton'

export function MovieListSkeleton(){
    const count = 12;

    return (
            <div className="mx-auto w-full max-w-5xl px-8 py-6" role="status" aria-label="Loading movies">
    <ul className="grid grid-cols-4 gap-6">
        {Array.from({ length: count }, (_, i) => (
            <li
                key={i}
                className="flex flex-col items-center justify-center gap-2 rounded border bg-black/15 p-4"
            >
                <Skeleton ClassName="h-6 w-3/4" />
                <Skeleton ClassName="h-48 w-32" />
            </li>
        ))}
    </ul>
</div>
    )
}