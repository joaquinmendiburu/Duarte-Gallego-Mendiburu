import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { CreateDeliveryTypeRequest } from './models/create-delivery-type-request.model';
import { UpdateDeliveryTypeRequest } from './models/update-delivery-type-request.model';
import { DeliveryTypeResponse } from './models/delivery-type-response.model';

@Injectable({ providedIn: 'root' })
export class DeliveryTypesApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('api/v1/delivery-types', http);
  }

  getAll(): Observable<DeliveryTypeResponse[]> {
    return this.get<DeliveryTypeResponse[]>();
  }

  create(request: CreateDeliveryTypeRequest): Observable<DeliveryTypeResponse> {
    return this.post<DeliveryTypeResponse>(request);
  }

  update(id: string, request: UpdateDeliveryTypeRequest): Observable<DeliveryTypeResponse> {
    return this.put<DeliveryTypeResponse>(request, `/${id}`);
  }
}
