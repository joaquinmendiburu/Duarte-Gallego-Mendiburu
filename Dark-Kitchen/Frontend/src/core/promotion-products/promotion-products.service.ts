import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PromotionProductsApiRepositoryService } from './promotion-products-api-repository.service';
import { CreatePromotionProductRequest } from './models/create-promotion-product-request.model';
import { PromotionProductResponse } from './models/promotion-product-response.model';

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
