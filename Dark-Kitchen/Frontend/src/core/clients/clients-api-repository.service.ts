import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { CreateUserRequest } from '../users/models/create-user-request.model';
import { UserResponse } from '../users/models/user-response.model';

@Injectable({ providedIn: 'root' })
export class ClientsApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('api/v1/clients', http);
  }

  register(request: CreateUserRequest): Observable<UserResponse> {
    return this.post<UserResponse>(request);
  }
}
