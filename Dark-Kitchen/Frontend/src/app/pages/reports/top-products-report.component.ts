import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { TopProductReportItemResponse } from '../../../core/reports/models';
import { ReportsService } from '../../../core/reports/reports.service';
import { ErrorMessageComponent, SpinnerComponent } from '../../components';

function dateRangeValidator(group: AbstractControl): ValidationErrors | null {
  const dateFrom: string = group.get('dateFrom')?.value ?? '';
  const dateTo: string = group.get('dateTo')?.value ?? '';
  if (dateFrom && dateTo && dateTo < dateFrom) {
    return { dateRange: true };
  }
  return null;
}

@Component({
  selector: 'app-top-products-report',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ErrorMessageComponent, SpinnerComponent],
  templateUrl: './top-products-report.component.html',
})
export class TopProductsReportComponent {
  products: TopProductReportItemResponse[] = [];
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
        dateFrom: ['', Validators.required],
        dateTo: ['', Validators.required],
      },
      { validators: dateRangeValidator }
    );
  }

  loadReport(): void {
    this.isLoading = true;
    this.errorMessage = null;
    const { dateFrom, dateTo } = this.filterForm.value;
    this._reportsService.getTopProductsReport({ dateFrom, dateTo }).subscribe({
      next: (products) => {
        this.products = products;
        this.hasSearched = true;
        this.isLoading = false;
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.products = [];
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
