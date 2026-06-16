import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { SalesReportRequest, SalesReportResponse, TopProductReportItemResponse, TopProductsReportRequest } from './models';

@Injectable({ providedIn: 'root' })
export class ReportsApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('/reports', http);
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
