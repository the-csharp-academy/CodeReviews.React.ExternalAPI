interface ErrorMessageProps {
    message: string
    fullPage?: boolean
}

export function ErrorMessage({ message, fullPage = false }: ErrorMessageProps) {
    const alert = (
        <div
            role="alert"
            className="inline-flex items-center justify-center w-fit min-w-48 min-h-24 max-w-md gap-2 rounded bg-red-100 px-6 py-3 text-red-700"
        >
            <strong className="font-bold">Error: </strong>
            <span className="block sm:inline">{message}</span>
        </div>
    )

    if (fullPage) {
        return <div className="fixed inset-0 flex items-center justify-center">{alert}</div>
    }

    return alert
}