import { apiFetch, toQueryString } from './client';
import type { Movie } from '../types/movie';
import type { MovieQuery } from '../types/movieQuery';
import type { PagedResponse } from '../types/pagedResponse';

export const getMovies = (query: MovieQuery = {
    PageNumber: 0,
    PageSize: 0,
    SearchTerm: undefined
}) =>
    apiFetch<PagedResponse<Movie>>(`/api/movies${toQueryString({ ...query })}`);

export const getMovieByTitle = (title: string) =>
    apiFetch<Movie>(`/api/movies/${encodeURIComponent(title)}`);