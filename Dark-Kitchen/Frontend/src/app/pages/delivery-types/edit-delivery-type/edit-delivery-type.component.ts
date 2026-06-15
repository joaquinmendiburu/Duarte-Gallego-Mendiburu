import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { DeliveryTypesService } from '../../../../core/delivery-types/delivery-types.service';
import { DeliveryTypeResponse } from '../../../../core/delivery-types/models';
import { ErrorMessageComponent } from '../../../components';

function noWhitespaceValidator(control: AbstractControl): ValidationErrors | null {
  const value: string = control.value ?? '';
  return value.trim().length === 0 && value.length > 0 ? { whitespace: true } : null;
}

@Component({
  selector: 'app-edit-delivery-type',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ErrorMessageComponent],
  templateUrl: './edit-delivery-type.component.html',
})
export class EditDeliveryTypeComponent implements OnInit {
  form: FormGroup;
  deliveryTypeId!: string;
  isLoading = false;
  errorMessage: string | null = null;

  constructor(
    private readonly _deliveryTypesService: DeliveryTypesService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder
  ) {
    this.form = this._fb.group({
      name: ['', [Validators.required, noWhitespaceValidator]],
      shippingCost: [null, [Validators.required, Validators.min(0)]],
      isActive: [true],
    });
  }

  ngOnInit(): void {
    const deliveryType = history.state.deliveryType as DeliveryTypeResponse | undefined;
    if (!deliveryType) {
      this._router.navigate(['/delivery-types']);
      return;
    }
    this.deliveryTypeId = deliveryType.id;
    this.form.patchValue({
      name: deliveryType.name,
      shippingCost: deliveryType.shippingCost,
      isActive: deliveryType.isActive,
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.isLoading = true;
    this.errorMessage = null;
    const { name, shippingCost, isActive } = this.form.value;
    this._deliveryTypesService.updateDeliveryType(this.deliveryTypeId, { name, shippingCost, isActive }).subscribe({
      next: () => this._router.navigate(['/delivery-types']),
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      },
    });
  }

  cancel(): void {
    this._router.navigate(['/delivery-types']);
  }

  get name() { return this.form.get('name')!; }
  get shippingCost() { return this.form.get('shippingCost')!; }
  get isActive() { return this.form.get('isActive')!; }
}
