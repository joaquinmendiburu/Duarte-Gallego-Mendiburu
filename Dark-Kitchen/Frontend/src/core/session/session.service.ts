import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { SessionApiRepositoryService } from './session-api-repository.service';
import { LoginRequest } from './models/login-request.model';
import { LoginResponse } from './models/login-response.model';

@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly _token$ = new BehaviorSubject<string | null>(
    localStorage.getItem('token')
  );

  get token(): Observable<string | null> {
    return this._token$.asObservable();
  }

  get currentToken(): string | null {
    return this._token$.value;
  }

  constructor(private readonly _repository: SessionApiRepositoryService) {}

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this._repository.login(credentials).pipe(
      tap((r) => {
        localStorage.setItem('token', r.token);
        this._token$.next(r.token);
      })
    );
  }

  logout(): Observable<void> {
    return this._repository.logout().pipe(
      tap(() => {
        localStorage.removeItem('token');
        this._token$.next(null);
      })
    );
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }
}
