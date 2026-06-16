import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { forkJoin } from 'rxjs';
import { ProductResponse } from '../../../../core/products/models';
import { ProductsService } from '../../../../core/products/products.service';
import { ToastService } from '../../../ui-state/toast.service';
import { getApiErrorMessage } from '../../../utils/api-error.util';

@Component({
  selector: 'app-edit-product',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './edit-product.component.html',
})
export class EditProductComponent implements OnInit, OnDestroy {
  form: FormGroup;
  product!: ProductResponse;
  images: File[] = [];
  existingImages: string[] = [];
  loadingImages = false;
  currentImageIndex = 0;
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

  ngOnInit(): void {
    const product = history.state.product as ProductResponse | undefined;
    if (!product) {
      this._router.navigate(['/products/manage']);
      return;
    }
    this.product = product;
    this.form.patchValue({
      code: product.code,
      name: product.name,
      description: product.description,
      productLine: product.productLine,
      category: product.category,
      price: product.price,
      isActive: product.isActive,
    });
    this.loadExistingImages();
  }

  ngOnDestroy(): void {
    this.existingImages.forEach(url => URL.revokeObjectURL(url));
  }

  private extractImageId(url: string): string {
    return url.split('/').pop()!;
  }

  private loadExistingImages(): void {
    if (!this.product.imageUrls.length) return;
    this.loadingImages = true;
    forkJoin(this.product.imageUrls.map(url => this._productsService.getProductImage(this.extractImageId(url)))).subscribe({
      next: (blobs) => {
        this.existingImages = blobs.map(blob => URL.createObjectURL(blob));
        this.loadingImages = false;
      },
      error: () => {
        this.loadingImages = false;
      }
    });
  }

  nextImage(): void {
    if (this.currentImageIndex < this.existingImages.length - 1) this.currentImageIndex++;
  }

  prevImage(): void {
    if (this.currentImageIndex > 0) this.currentImageIndex--;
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
    this._productsService.updateProduct(this.product.id, { code, name, description, productLine, category, price, isActive }, this.images).subscribe({
      next: () => {
        this._toastService.success('Product updated successfully');
        this._router.navigate(['/products/manage']);
      },
      error: (err: Error) => {
        this._toastService.error(`Could not update product: ${getApiErrorMessage(err)}`);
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
