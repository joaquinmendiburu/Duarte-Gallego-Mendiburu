import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, AbstractControl, ValidationErrors } from '@angular/forms';
import { ReportsService } from '../../../core/reports/reports.service';
import { SalesReportResponse } from '../../../core/reports/models/sales-report-response.model';
import { ErrorMessageComponent } from '../../components/error-message/error-message.component';

function salesDateRangeValidator(group: AbstractControl): ValidationErrors | null {
  const dateFrom: string = group.get('dateFrom')?.value ?? '';
  const dateTo: string = group.get('dateTo')?.value ?? '';
  if ((dateFrom && !dateTo) || (!dateFrom && dateTo)) {
    return { dateBothRequired: true };
  }
  if (dateFrom && dateTo && dateTo < dateFrom) {
    return { dateRange: true };
  }
  return null;
}

@Component({
  selector: 'app-sales-report',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ErrorMessageComponent],
  templateUrl: './sales-report.component.html',
})
export class SalesReportComponent {
  report: SalesReportResponse | null = null;
  isLoading = false;
  hasSearched = false;
  errorMessage: string | null = null;
  filterForm: FormGroup;

  constructor(
    private readonly _reportsService: ReportsService,
    private readonly _fb: FormBuilder
  ) {
    this.filterForm = this._fb.group(
      {
        dateFrom: [''],
        dateTo: [''],
      },
      { validators: salesDateRangeValidator }
    );
  }

  loadReport(): void {
    this.isLoading = true;
    this.errorMessage = null;
    const { dateFrom, dateTo } = this.filterForm.value;
    const request = {
      dateFrom: dateFrom?.trim() || undefined,
      dateTo: dateTo?.trim() || undefined,
    };
    this._reportsService.getSalesReport(request).subscribe({
      next: (report) => {
        this.report = report;
        this.hasSearched = true;
        this.isLoading = false;
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.report = null;
        this.hasSearched = true;
        this.isLoading = false;
      },
    });
  }

  search(): void {
    if (this.filterForm.invalid) {
      this.filterForm.markAllAsTouched();
      return;
    }
    this.loadReport();
  }

  onKeyEnter(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      this.search();
    }
  }

  get dateFrom() { return this.filterForm.get('dateFrom')!; }
  get dateTo() { return this.filterForm.get('dateTo')!; }
}
