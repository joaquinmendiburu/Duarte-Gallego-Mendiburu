import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ProductsService } from '../../../../core/products/products.service';
import { ToastService } from '../../../ui-state/toast.service';
import { getApiErrorMessage } from '../../../utils/api-error.util';

@Component({
  selector: 'app-add-product',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './add-product.component.html',
})
export class AddProductComponent {
  form: FormGroup;
  images: File[] = [];
  isLoading = false;

  constructor(
    private readonly _productsService: ProductsService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder,
    private readonly _toastService: ToastService
  ) {
    this.form = this._fb.group({
      code: ['', Validators.required],
      name: ['', Validators.required],
      description: ['', Validators.required],
      productLine: ['', Validators.required],
      category: ['', Validators.required],
      price: [null, [Validators.required, Validators.min(0.01)]],
      isActive: [true],
    });
  }

  onImagesChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.images = input.files ? Array.from(input.files) : [];
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.isLoading = true;
    const { code, name, description, productLine, category, price, isActive } = this.form.value;
    this._productsService.createProduct({ code, name, description, productLine, category, price, isActive }, this.images).subscribe({
      next: () => {
        this._toastService.success('Product created successfully');
        this._router.navigate(['/products/manage']);
      },
      error: (err: Error) => {
        this._toastService.error(`Could not create product: ${getApiErrorMessage(err)}`);
        this.isLoading = false;
      },
    });
  }

  cancel(): void {
    this._router.navigate(['/products/manage']);
  }

  get code() { return this.form.get('code')!; }
  get name() { return this.form.get('name')!; }
  get description() { return this.form.get('description')!; }
  get productLine() { return this.form.get('productLine')!; }
  get category() { return this.form.get('category')!; }
  get price() { return this.form.get('price')!; }
}
