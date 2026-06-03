import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UsersApiRepositoryService } from './users-api-repository.service';
import { CreateUserRequest } from './models/create-user-request.model';
import { UpdateUserRequest } from './models/update-user-request.model';
import { GetUsersRequest } from './models/get-users-request.model';
import { UserResponse } from './models/user-response.model';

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
