import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router } from '@angular/router';
import { PromotionsService } from '../../../../core/promotions/promotions.service';
import { ErrorMessageComponent } from '../../../components/error-message/error-message.component';

function noWhitespaceValidator(control: AbstractControl): ValidationErrors | null {
  const value: string = control.value ?? '';
  return value.trim().length === 0 && value.length > 0 ? { whitespace: true } : null;
}

function dateRangeValidator(group: AbstractControl): ValidationErrors | null {
  const validFrom: string = group.get('validFrom')?.value ?? '';
  const validTo: string = group.get('validTo')?.value ?? '';
  if (validFrom && validTo && validTo < validFrom) {
    return { dateRange: true };
  }
  return null;
}

@Component({
  selector: 'app-add-promotion',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ErrorMessageComponent],
  templateUrl: './add-promotion.component.html',
})
export class AddPromotionComponent {
  form: FormGroup;
  isLoading = false;
  errorMessage: string | null = null;

  constructor(
    private readonly _promotionsService: PromotionsService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder
  ) {
    this.form = this._fb.group(
      {
        name: ['', [Validators.required, noWhitespaceValidator]],
        discountPercentage: [null, [Validators.required, Validators.min(0.01), Validators.max(100)]],
        validFrom: ['', Validators.required],
        validTo: ['', Validators.required],
      },
      { validators: dateRangeValidator }
    );
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.isLoading = true;
    this.errorMessage = null;
    const { name, discountPercentage, validFrom, validTo } = this.form.value;
    this._promotionsService.createPromotion({ name, discountPercentage, validFrom, validTo }).subscribe({
      next: () => this._router.navigate(['/promotions/manage']),
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      },
    });
  }

  cancel(): void {
    this._router.navigate(['/promotions/manage']);
  }

  get name() { return this.form.get('name')!; }
  get discountPercentage() { return this.form.get('discountPercentage')!; }
  get validFrom() { return this.form.get('validFrom')!; }
  get validTo() { return this.form.get('validTo')!; }
}
