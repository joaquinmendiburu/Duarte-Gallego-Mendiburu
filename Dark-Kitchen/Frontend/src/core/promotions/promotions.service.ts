import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePromotionRequest, GetPromotionsRequest, PromotionResponse, UpdatePromotionRequest } from './models';
import { PromotionsApiRepositoryService } from './promotions-api-repository.service';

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
}
