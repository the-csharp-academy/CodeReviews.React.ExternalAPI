import { apiFetch } from './client';
import type { TmdbMovie } from '../types/tmdbMovie';

export const getTmdbInfo = (tmdbId: number) => 
    apiFetch<TmdbMovie>(`/api/tmdb/${encodeURIComponent(tmdbId.toString())}`);