import { SalesReportClientResponse } from './sales-report-client-response.model';

export interface SalesReportPeriodResponse {
  year: number;
  month: number;
  clients: SalesReportClientResponse[];
  periodTotal: number;
}
