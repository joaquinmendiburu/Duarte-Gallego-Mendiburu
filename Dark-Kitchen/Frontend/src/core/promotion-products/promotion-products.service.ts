import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePromotionProductRequest, PromotionProductResponse } from './models';
import { PromotionProductsApiRepositoryService } from './promotion-products-api-repository.service';

@Injectable({ providedIn: 'root' })
export class PromotionProductsService {
  constructor(private readonly _repository: PromotionProductsApiRepositoryService) {}

  associate(request: CreatePromotionProductRequest): Observable<PromotionProductResponse> {
    return this._repository.associate(request);
  }

  disassociate(id: string): Observable<void> {
    return this._repository.disassociate(id);
  }
}
