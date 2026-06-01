import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { LoginRequest } from './models/login-request.model';
import { LoginResponse } from './models/login-response.model';

@Injectable({ providedIn: 'root' })
export class SessionApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('api/v1/auth', http);
  }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.post<LoginResponse>(credentials, '/login');
  }

  logout(): Observable<void> {
    return this.post<void>(null, '/logout');
  }
}
