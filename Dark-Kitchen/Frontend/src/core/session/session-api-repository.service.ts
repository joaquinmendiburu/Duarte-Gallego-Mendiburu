import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { LoginRequest } from './models/login-request.model';
import { LoginResponse } from './models/login-response.model';

@Injectable({ providedIn: 'root' })
export class SessionApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('api/v1/sessions', http);
  }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.post<LoginResponse>(credentials);
  }

  getById(sessionId: string): Observable<LoginResponse> {
    return this.get<LoginResponse>(`/${sessionId}`);
  }

  logout(): Observable<void> {
    return this.delete<void>();
  }
}
