import {describe, it, expect, vi, } from 'vitest';
import { getMovies, getMovieByTitle } from './movies';

const sampleMovies = [
    { title: 'test movie one', imageUrl: 'test-image-url-one' },
    { title: 'test movie two', imageUrl: 'test-image-url-two' }
]

describe('getMovies', () => {
    it('Should send the correct query string and return the parsed result', async () => {
        const fetchMock = vi.spyOn(globalThis, 'fetch').mockResolvedValue(
            new Response(JSON.stringify(sampleMovies), { status: 200 })
        )

        const items = await getMovies({ PageNumber: 1, PageSize: 10, SearchTerm: undefined})

        expect(fetchMock).toHaveBeenCalledWith(`http://localhost:5000/api/movies?PageNumber=1&PageSize=10`)
        expect(items).toEqual(sampleMovies)
    })

    it('Should send the correct query string and return the parsed result when search term is provided', async () => {
        const fetchMock = vi.spyOn(globalThis, 'fetch').mockResolvedValue(
            new Response(JSON.stringify(sampleMovies), { status: 200 })
        )

        const items = await getMovies({ PageNumber: 1, PageSize: 10, SearchTerm: 'test' })

        expect(fetchMock).toHaveBeenCalledWith(`http://localhost:5000/api/movies?PageNumber=1&PageSize=10&SearchTerm=test`)
        expect(items).toEqual(sampleMovies)
    })
})

describe ('getMovieByTitle', () => {
    it('Should encode the title into the path and return the parsed result', async () => {
        const fetchMock = vi.spyOn(globalThis, 'fetch').mockResolvedValue(
            new Response(JSON.stringify({ title: 'Fast & Furious', imageUrl: 'fast-and-furious.jpg' }), { status: 200 })
        )

        const item = await getMovieByTitle('Fast & Furious')

        expect(fetchMock).toHaveBeenCalledWith(`http://localhost:5000/api/movies/Fast%20%26%20Furious`)
        expect(item).toEqual({ title: 'Fast & Furious', imageUrl: 'fast-and-furious.jpg' })
    })
})