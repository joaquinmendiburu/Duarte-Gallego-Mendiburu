import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { DeliveryTypesApiRepositoryService } from './delivery-types-api-repository.service';
import { CreateDeliveryTypeRequest } from './models/create-delivery-type-request.model';
import { UpdateDeliveryTypeRequest } from './models/update-delivery-type-request.model';
import { DeliveryTypeResponse } from './models/delivery-type-response.model';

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
