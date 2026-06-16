import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { SalesReportRequest, SalesReportResponse, TopProductReportItemResponse, TopProductsReportRequest } from './models';
import { ReportsApiRepositoryService } from './reports-api-repository.service';

@Injectable({ providedIn: 'root' })
export class ReportsService {
  constructor(private readonly _repository: ReportsApiRepositoryService) {}

  getSalesReport(request?: SalesReportRequest): Observable<SalesReportResponse> {
    return this._repository.getSales(request);
  }

  getTopProductsReport(request?: TopProductsReportRequest): Observable<TopProductReportItemResponse[]> {
    return this._repository.getTopProducts(request);
  }
}
