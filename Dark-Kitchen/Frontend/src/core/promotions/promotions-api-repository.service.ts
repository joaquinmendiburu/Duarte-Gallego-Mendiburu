import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { CreatePromotionRequest } from './models/create-promotion-request.model';
import { UpdatePromotionRequest } from './models/update-promotion-request.model';
import { GetPromotionsRequest } from './models/get-promotions-request.model';
import { AssociateProductRequest } from './models/associate-product-request.model';
import { PromotionResponse } from './models/promotion-response.model';

@Injectable({ providedIn: 'root' })
export class PromotionsApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('api/v1/promotions', http);
  }

  create(request: CreatePromotionRequest): Observable<PromotionResponse> {
    return this.post<PromotionResponse>(request);
  }

  update(id: string, request: UpdatePromotionRequest): Observable<PromotionResponse> {
    return this.put<PromotionResponse>(request, `/${id}`);
  }

  getAll(request?: GetPromotionsRequest): Observable<PromotionResponse[]> {
    let params = new HttpParams();
    if (request?.date) params = params.set('date', request.date);
    if (request?.productLine) params = params.set('productLine', request.productLine);
    if (request?.productCode) params = params.set('productCode', request.productCode);
    if (request?.includeAll !== undefined) params = params.set('includeAll', String(request.includeAll));
    return this.get<PromotionResponse[]>('', params);
  }

  associateProduct(promotionId: string, request: AssociateProductRequest): Observable<PromotionResponse> {
    return this.post<PromotionResponse>(request, `/${promotionId}/products`);
  }

  disassociateProduct(promotionId: string, productId: string): Observable<void> {
    return this.delete<void>(`/${promotionId}/products/${productId}`);
  }
}
