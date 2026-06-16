import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateUserRequest, GetUsersRequest, UpdateUserRequest, UserResponse } from './models';
import { UsersApiRepositoryService } from './users-api-repository.service';

@Injectable({ providedIn: 'root' })
export class UsersService {
  constructor(private readonly _repository: UsersApiRepositoryService) {}

  createUser(request: CreateUserRequest): Observable<UserResponse> {
    return this._repository.create(request);
  }

  getUsers(request?: GetUsersRequest): Observable<UserResponse[]> {
    return this._repository.getAll(request);
  }

  updateUser(id: string, request: UpdateUserRequest): Observable<UserResponse> {
    return this._repository.update(id, request);
  }

  deleteUser(id: string): Observable<void> {
    return this._repository.deleteUser(id);
  }
}
