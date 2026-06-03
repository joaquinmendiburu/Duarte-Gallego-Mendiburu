import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PromotionsApiRepositoryService } from './promotions-api-repository.service';
import { CreatePromotionRequest } from './models/create-promotion-request.model';
import { UpdatePromotionRequest } from './models/update-promotion-request.model';
import { GetPromotionsRequest } from './models/get-promotions-request.model';
import { AssociateProductRequest } from './models/associate-product-request.model';
import { PromotionResponse } from './models/promotion-response.model';

@Injectable({ providedIn: 'root' })
export class PromotionsService {
  constructor(private readonly _repository: PromotionsApiRepositoryService) {}

  createPromotion(request: CreatePromotionRequest): Observable<PromotionResponse> {
    return this._repository.create(request);
  }

  updatePromotion(id: string, request: UpdatePromotionRequest): Observable<PromotionResponse> {
    return this._repository.update(id, request);
  }

  getPromotions(request?: GetPromotionsRequest): Observable<PromotionResponse[]> {
    return this._repository.getAll(request);
  }

  associateProduct(promotionId: string, request: AssociateProductRequest): Observable<PromotionResponse> {
    return this._repository.associateProduct(promotionId, request);
  }

  disassociateProduct(promotionId: string, productId: string): Observable<void> {
    return this._repository.disassociateProduct(promotionId, productId);
  }
}
