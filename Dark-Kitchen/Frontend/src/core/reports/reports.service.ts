import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ReportsApiRepositoryService } from './reports-api-repository.service';
import { SalesReportRequest } from './models/sales-report-request.model';
import { TopProductsReportRequest } from './models/top-products-report-request.model';
import { SalesReportResponse } from './models/sales-report-response.model';
import { TopProductReportItemResponse } from './models/top-product-report-item-response.model';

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
