const BASE_URL = import.meta.env.VITE_API_URL;

type QueryValue = string | number | undefined | null;

export function toQueryString(params: Record<string, QueryValue>): string {
    const search = new URLSearchParams();
    for (const [key, value] of Object.entries(params)){
        if (value !== undefined && value !== null) {
            search.append(key, value.toString());
        }
    }

    const queryString = search.toString();
    return queryString ? `?${queryString}` : '';
}

export async function apiFetch<T>(path: string): Promise<T> {
    const res = await fetch(`${BASE_URL}${path}`)
    if (!res.ok) throw new Error(`API error: ${res.status}`)
    return res.json() as Promise<T>
}