import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ProductsService } from '../../../../core/products/products.service';
import { ErrorMessageComponent } from '../../../components/error-message/error-message.component';

@Component({
  selector: 'app-add-product',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ErrorMessageComponent],
  templateUrl: './add-product.component.html',
})
export class AddProductComponent {
  form: FormGroup;
  images: File[] = [];
  isLoading = false;
  errorMessage: string | null = null;

  constructor(
    private readonly _productsService: ProductsService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder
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
    this.errorMessage = null;
    const { code, name, description, productLine, category, price, isActive } = this.form.value;
    this._productsService.createProduct({ code, name, description, productLine, category, price, isActive }, this.images).subscribe({
      next: () => this._router.navigate(['/products/manage']),
      error: (err: Error) => {
        this.errorMessage = err.message;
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
