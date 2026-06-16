import { SalesReportPeriodResponse } from './sales-report-period-response.model';

export interface SalesReportResponse {
  periods: SalesReportPeriodResponse[];
  grandTotal: number;
}
