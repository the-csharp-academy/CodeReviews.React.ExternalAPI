import { describe, it, expect, vi} from 'vitest'
import { getTmdbInfo } from './tmdb'

describe ('getTmdbInfo', () => {
    it('Should encode the title into the path and return the parsed result', async () => {
        const fetchMock = vi.spyOn(globalThis, 'fetch').mockResolvedValue(
            new Response(JSON.stringify({ description: 'Test description', rating: 8.5 }), { status: 200 })
        )

        const item = await getTmdbInfo(12345)

        expect(fetchMock).toHaveBeenCalledWith(`http://localhost:5000/api/tmdb/12345`)
        expect(item).toEqual({ description: 'Test description', rating: 8.5 })
    })
})