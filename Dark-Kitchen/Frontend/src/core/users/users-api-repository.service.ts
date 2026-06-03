import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { CreateUserRequest } from './models/create-user-request.model';
import { UpdateUserRequest } from './models/update-user-request.model';
import { GetUsersRequest } from './models/get-users-request.model';
import { UserResponse } from './models/user-response.model';

@Injectable({ providedIn: 'root' })
export class UsersApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('api/v1/users', http);
  }

  create(request: CreateUserRequest): Observable<UserResponse> {
    return this.post<UserResponse>(request);
  }

  getAll(request?: GetUsersRequest): Observable<UserResponse[]> {
    let params = new HttpParams();
    if (request?.roles) {
      request.roles.forEach((r) => (params = params.append('roles', r)));
    }
    if (request?.firstName) params = params.set('firstName', request.firstName);
    if (request?.lastName) params = params.set('lastName', request.lastName);
    return this.get<UserResponse[]>('', params);
  }

  update(id: string, request: UpdateUserRequest): Observable<UserResponse> {
    return this.patch<UserResponse>(request, `/${id}`);
  }

  deleteUser(id: string): Observable<void> {
    return this.delete<void>(`/${id}`);
  }
}
