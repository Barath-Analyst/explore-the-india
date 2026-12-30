import { HttpClient, HttpInterceptorFn } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';

const API = '/api';
const SESSION_KEY = 'explore-india-session';

export interface Session {
  accessToken: string;
  expiresAtUtc: string;
  username: string;
  role: 'Admin' | 'User';
}

export interface PlaceSummary {
  placeId: number;
  name: string;
  imageUrl: string | null;
  description: string;
  bestTimeToVisit: string;
  entryFeeInr: number;
  averageRating: number;
  reviewCount: number;
}

export interface Review {
  reviewId: number;
  username: string;
  rating: number;
  comment: string;
  createdAt: string;
}

export interface PlaceDetails extends PlaceSummary {
  roadRoute: string;
  railRoute: string;
  airRoute: string;
  reviews: Review[];
}

export interface PlaceForm {
  name: string;
  description: string;
  bestTimeToVisit: string;
  entryFeeInr: number;
  roadRoute: string;
  railRoute: string;
  airRoute: string;
  image?: File | null;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly sessionState = signal<Session | null>(this.restoreSession());
  readonly session = this.sessionState.asReadonly();

  constructor(private readonly http: HttpClient) {}

  login(role: 'Admin' | 'User', username: string, password: string): Observable<Session> {
    const endpoint = role === 'Admin' ? 'admin' : 'user';
    return this.http.post<Session>(`${API}/auth/login/${endpoint}`, { username, password }).pipe(tap(session => this.saveSession(session)));
  }

  register(role: 'Admin' | 'User', data: { username: string; email: string; password: string; gender: string; adminCode?: string }): Observable<Session> {
    const endpoint = role === 'Admin' ? 'admin' : 'user';
    return this.http.post<Session>(`${API}/auth/register/${endpoint}`, data).pipe(tap(session => this.saveSession(session)));
  }

  logout(): void {
    localStorage.removeItem(SESSION_KEY);
    this.sessionState.set(null);
  }

  private saveSession(session: Session): void {
    localStorage.setItem(SESSION_KEY, JSON.stringify(session));
    this.sessionState.set(session);
  }

  private restoreSession(): Session | null {
    const saved = localStorage.getItem(SESSION_KEY);
    if (!saved) return null;
    try {
      const session = JSON.parse(saved) as Session;
      if (!session.accessToken || new Date(session.expiresAtUtc).getTime() <= Date.now()) {
        localStorage.removeItem(SESSION_KEY);
        return null;
      }
      return session;
    } catch {
      localStorage.removeItem(SESSION_KEY);
      return null;
    }
  }
}

@Injectable({ providedIn: 'root' })
export class PlacesService {
  constructor(private readonly http: HttpClient) {}

  getPlaces(search = '', season = ''): Observable<PlaceSummary[]> {
    const params: Record<string, string> = {};
    if (search.trim()) params['search'] = search.trim();
    if (season) params['bestTimeToVisit'] = season;
    return this.http.get<PlaceSummary[]>(`${API}/places`, { params });
  }

  getPlace(id: number): Observable<PlaceDetails> {
    return this.http.get<PlaceDetails>(`${API}/places/${id}`);
  }

  getFavourites(): Observable<PlaceSummary[]> {
    return this.http.get<PlaceSummary[]>(`${API}/favourites`);
  }

  addFavourite(placeId: number): Observable<void> {
    return this.http.post<void>(`${API}/favourites/${placeId}`, {});
  }

  removeFavourite(placeId: number): Observable<void> {
    return this.http.delete<void>(`${API}/favourites/${placeId}`);
  }

  addReview(placeId: number, rating: number, comment: string): Observable<Review> {
    return this.http.post<Review>(`${API}/places/${placeId}/reviews`, { rating, comment });
  }

  savePlace(form: PlaceForm, id?: number): Observable<PlaceSummary> {
    const body = new FormData();
    body.append('name', form.name);
    body.append('description', form.description);
    body.append('bestTimeToVisit', form.bestTimeToVisit);
    body.append('entryFeeInr', String(form.entryFeeInr));
    body.append('roadRoute', form.roadRoute);
    body.append('railRoute', form.railRoute);
    body.append('airRoute', form.airRoute);
    if (form.image) body.append('image', form.image, form.image.name);
    return id
      ? this.http.put<PlaceSummary>(`${API}/admin/places/${id}`, body)
      : this.http.post<PlaceSummary>(`${API}/admin/places`, body);
  }

  deletePlace(id: number): Observable<void> {
    return this.http.delete<void>(`${API}/admin/places/${id}`);
  }

  getAdminPlaces(): Observable<PlaceSummary[]> {
    return this.http.get<PlaceSummary[]>(`${API}/admin/places`);
  }
}

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const session = inject(AuthService).session();
  return next(session ? request.clone({ setHeaders: { Authorization: `Bearer ${session.accessToken}` } }) : request);
};
