import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { AuditLogsService } from '../../../core/audit-logs/audit-logs.service';
import { AuditLogResponse } from '../../../core/audit-logs/models/audit-log-response.model';
import { ErrorMessageComponent } from '../../components/error-message/error-message.component';

function dateRangeValidator(group: AbstractControl): ValidationErrors | null {
  const dateFrom: string = group.get('dateFrom')?.value ?? '';
  const dateTo: string = group.get('dateTo')?.value ?? '';
  if (dateFrom && dateTo && dateTo <= dateFrom) {
    return { dateRange: true };
  }
  return null;
}

@Component({
  selector: 'app-audit-logs',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ErrorMessageComponent],
  templateUrl: './audit-logs.component.html',
})
export class AuditLogsComponent {
  readonly entityOptions: string[] = ['Product', 'Promotion'];
  auditLogs: AuditLogResponse[] = [];
  isLoading = false;
  hasSearched = false;
  errorMessage: string | null = null;
  filterForm: FormGroup;

  constructor(
    private readonly _auditLogsService: AuditLogsService,
    private readonly _fb: FormBuilder
  ) {
    this.filterForm = this._fb.group(
      {
        entityName: ['', Validators.required],
        entityId: ['', Validators.required],
        dateFrom: ['', Validators.required],
        dateTo: ['', Validators.required],
      },
      { validators: dateRangeValidator }
    );
  }

  private toIso8601(localValue: string): string {
    return new Date(localValue).toISOString();
  }

  loadAuditLogs(): void {
    this.isLoading = true;
    this.errorMessage = null;
    const { entityName, entityId, dateFrom, dateTo } = this.filterForm.value;
    this._auditLogsService
      .getAuditLogs({
        entityName,
        entityId,
        dateFrom: this.toIso8601(dateFrom),
        dateTo: this.toIso8601(dateTo),
      })
      .subscribe({
        next: (auditLogs) => {
          this.auditLogs = auditLogs;
          this.hasSearched = true;
          this.isLoading = false;
        },
        error: (err: Error) => {
          this.errorMessage = err.message;
          this.auditLogs = [];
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
    this.loadAuditLogs();
  }

  onKeyEnter(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      this.search();
    }
  }

  get entityName() { return this.filterForm.get('entityName')!; }
  get entityId() { return this.filterForm.get('entityId')!; }
  get dateFrom() { return this.filterForm.get('dateFrom')!; }
  get dateTo() { return this.filterForm.get('dateTo')!; }
}
