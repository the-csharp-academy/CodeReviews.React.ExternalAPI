export default function PaginationButtons({onLastPage, onNextPage}: {onLastPage: () => void, onNextPage: () => void}) {
    return <div className="flex items-center justify-center gap-4 p-4">
                <button type="button" className="rounded bg-black hover:bg-black/80 text-white" onClick={onLastPage}>
                    Last page
                </button>
                <button type="button" className="rounded bg-black hover:bg-black/80 text-white" onClick={onNextPage}>
                    Next page
                </button>
            </div>
}