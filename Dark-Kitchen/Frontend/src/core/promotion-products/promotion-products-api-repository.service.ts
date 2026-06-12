import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { CreatePromotionProductRequest } from './models/create-promotion-product-request.model';
import { PromotionProductResponse } from './models/promotion-product-response.model';

@Injectable({ providedIn: 'root' })
export class PromotionProductsApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('/promotion-products', http);
  }

  associate(request: CreatePromotionProductRequest): Observable<PromotionProductResponse> {
    return this.post<PromotionProductResponse>(request);
  }

  disassociate(id: string): Observable<void> {
    return this.delete<void>(`/${id}`);
  }
}
