import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { SalesReportRequest } from './models/sales-report-request.model';
import { TopProductsReportRequest } from './models/top-products-report-request.model';
import { SalesReportResponse } from './models/sales-report-response.model';
import { TopProductReportItemResponse } from './models/top-product-report-item-response.model';

@Injectable({ providedIn: 'root' })
export class ReportsApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('api/v1/reports', http);
  }

  getSales(request?: SalesReportRequest): Observable<SalesReportResponse> {
    let params = new HttpParams();
    if (request?.dateFrom) params = params.set('dateFrom', request.dateFrom);
    if (request?.dateTo) params = params.set('dateTo', request.dateTo);
    return this.get<SalesReportResponse>('/sales', params);
  }

  getTopProducts(request?: TopProductsReportRequest): Observable<TopProductReportItemResponse[]> {
    let params = new HttpParams();
    if (request?.dateFrom) params = params.set('dateFrom', request.dateFrom);
    if (request?.dateTo) params = params.set('dateTo', request.dateTo);
    return this.get<TopProductReportItemResponse[]>('/top-products', params);
  }
}
