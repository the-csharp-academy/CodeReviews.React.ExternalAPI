import { describe, it, expect, vi, } from 'vitest'
import { toQueryString, apiFetch } from './client'

describe('toQueryString', () => {
    it('Should skip undefined and null values', () => {
        expect(toQueryString({ search: 'test', page: undefined, filter: null })).toBe('?search=test')
    })

    it('Should return an empty string when no parameters are passed through', () => {
        expect(toQueryString({})).toBe('')
    })

    it('Should properly encode special characters in the query string', () => {
        expect(toQueryString({ search: 'test & filter' })).toBe('?search=test+%26+filter')
    })
})

describe('apiFetch', () => {
    it('Should throw an error when response is not OK', async () => {
        vi.spyOn(globalThis, 'fetch').mockResolvedValueOnce(
            new Response('', { status: 404 })
        )

        await expect(apiFetch('/test')).rejects.toThrow('API error: 404')
    })

    it('Should return parsed value when response is OK', async () => {
        vi.spyOn(globalThis, 'fetch').mockResolvedValueOnce(
            new Response(JSON.stringify({ test: 'value' }), { status: 200 })
        )

        const result = await apiFetch('/test')
        expect(result).toEqual({ test: 'value' })
    })
})