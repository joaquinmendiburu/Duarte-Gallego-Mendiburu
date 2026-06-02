import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ClientsApiRepositoryService } from './clients-api-repository.service';
import { CreateUserRequest } from '../users/models/create-user-request.model';
import { UserResponse } from '../users/models/user-response.model';

@Injectable({ providedIn: 'root' })
export class ClientsService {
  constructor(private readonly _repository: ClientsApiRepositoryService) {}

  register(request: CreateUserRequest): Observable<UserResponse> {
    return this._repository.register(request);
  }
}
