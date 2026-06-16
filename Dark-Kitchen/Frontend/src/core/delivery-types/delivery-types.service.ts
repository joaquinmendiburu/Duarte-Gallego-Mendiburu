import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { DeliveryTypesApiRepositoryService } from './delivery-types-api-repository.service';
import { CreateDeliveryTypeRequest, DeliveryTypeResponse, UpdateDeliveryTypeRequest } from './models';

@Injectable({ providedIn: 'root' })
export class DeliveryTypesService {
  constructor(private readonly _repository: DeliveryTypesApiRepositoryService) {}

  getDeliveryTypes(): Observable<DeliveryTypeResponse[]> {
    return this._repository.getAll();
  }

  createDeliveryType(request: CreateDeliveryTypeRequest): Observable<DeliveryTypeResponse> {
    return this._repository.create(request);
  }

  updateDeliveryType(
    id: string,
    request: UpdateDeliveryTypeRequest
  ): Observable<DeliveryTypeResponse> {
    return this._repository.update(id, request);
  }
}
