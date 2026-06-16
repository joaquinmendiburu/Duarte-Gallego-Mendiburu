import { Injectable } from '@angular/core';
import { BehaviorSubject, fromEvent, Observable, of } from 'rxjs';
import { catchError, filter, map, tap } from 'rxjs/operators';
import { LoginRequest, LoginResponse } from './models';
import { SessionApiRepositoryService } from './session-api-repository.service';

const STORAGE_KEYS = { token: 'token', sessionId: 'sessionId', role: 'role', userId: 'userId' } as const;

@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly _token$ = new BehaviorSubject<string | null>(localStorage.getItem(STORAGE_KEYS.token));

  get token(): Observable<string | null> {
    return this._token$.asObservable();
  }

  readonly sessionInvalidated$ = fromEvent<StorageEvent>(window, 'storage').pipe(
    filter(event => event.key === STORAGE_KEYS.token && event.newValue === null),
    map(() => void 0 as void)
  );

  get currentToken(): string | null {
    return this._token$.value;
  }

  get currentSessionId(): string | null {
    return localStorage.getItem(STORAGE_KEYS.sessionId);
  }

  get currentRole(): string | null {
    return localStorage.getItem(STORAGE_KEYS.role);
  }

  get currentUserId(): string | null {
    return localStorage.getItem(STORAGE_KEYS.userId);
  }

  constructor(private readonly _repository: SessionApiRepositoryService) {}

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this._repository
      .login(credentials)
      .pipe(tap((r) => this.persistSession(r)));
  }

  logout(): Observable<void> {
    return this._repository.logout().pipe(tap(() => this.clearSession()));
  }

  revalidateSession(): Observable<void> {
    if (!this.isLoggedIn()) {
      return of(void 0);
    }

    const sessionId = this.currentSessionId;
    if (!sessionId) {
      this.clearSession();
      return of(void 0);
    }

    return this._repository.getById(sessionId).pipe(
      tap((response) => this.syncSessionFromServer(response)),
      map(() => void 0),
      catchError(() => {
        this.clearSession();
        return of(void 0);
      })
    );
  }

  isLoggedIn(): boolean {
    return !!this.currentToken;
  }

  getStoredItem(key: string): string | null {
    return localStorage.getItem(key);
  }

  setStoredItem(key: string, value: string): void {
    localStorage.setItem(key, value);
  }

  hasAnyRole(roles: string[]): boolean {
    const role = this.currentRole;
    return !!role && roles.includes(role);
  }

  clearSession(): void {
    localStorage.removeItem(STORAGE_KEYS.token);
    localStorage.removeItem(STORAGE_KEYS.sessionId);
    localStorage.removeItem(STORAGE_KEYS.role);
    localStorage.removeItem(STORAGE_KEYS.userId);
    this._token$.next(null);
  }

  private persistSession(response: LoginResponse): void {
    localStorage.setItem(STORAGE_KEYS.token, response.token);
    localStorage.setItem(STORAGE_KEYS.sessionId, response.id);
    localStorage.setItem(STORAGE_KEYS.role, response.role);
    localStorage.setItem(STORAGE_KEYS.userId, response.userId);
    this._token$.next(response.token);
  }

  private syncSessionFromServer(response: LoginResponse): void {
    localStorage.setItem(STORAGE_KEYS.sessionId, response.id);
    localStorage.setItem(STORAGE_KEYS.role, response.role);
    localStorage.setItem(STORAGE_KEYS.userId, response.userId);
  }
}
