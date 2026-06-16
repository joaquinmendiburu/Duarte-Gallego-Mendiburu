import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormControl, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ProductResponse, ProductSummaryResponse } from '../../../../core/products/models';
import { ProductsService } from '../../../../core/products/products.service';
import { PromotionProductsService } from '../../../../core/promotion-products/promotion-products.service';
import { PromotionResponse } from '../../../../core/promotions/models';
import { PromotionsService } from '../../../../core/promotions/promotions.service';
import { ErrorMessageComponent } from '../../../components';
import { ToastService } from '../../../ui-state/toast.service';
import { getApiErrorMessage } from '../../../utils/api-error.util';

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
  selector: 'app-edit-promotion',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ErrorMessageComponent],
  templateUrl: './edit-promotion.component.html',
})
export class EditPromotionComponent implements OnInit {
  form: FormGroup;
  promotionId!: string;
  isLoading = false;

  associatedProducts: ProductSummaryResponse[] = [];
  availableProducts: ProductResponse[] = [];
  productControl = new FormControl<string>('', { nonNullable: true });
  isProductActionInProgress = false;
  productErrorMessage: string | null = null;

  constructor(
    private readonly _promotionsService: PromotionsService,
    private readonly _promotionProductsService: PromotionProductsService,
    private readonly _productsService: ProductsService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder,
    private readonly _toastService: ToastService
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

  ngOnInit(): void {
    const promotion = history.state.promotion as PromotionResponse | undefined;
    if (!promotion) {
      this._router.navigate(['/promotions/manage']);
      return;
    }
    this.promotionId = promotion.id;
    this.associatedProducts = promotion.products;
    this.form.patchValue({
      name: promotion.name,
      discountPercentage: promotion.discountPercentage,
      validFrom: promotion.validFrom,
      validTo: promotion.validTo,
    });
    this.loadAvailableProducts();
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.isLoading = true;
    const { name, discountPercentage, validFrom, validTo } = this.form.value;
    this._promotionsService.updatePromotion(this.promotionId, { name, discountPercentage, validFrom, validTo }).subscribe({
      next: () => {
        this._toastService.success('Promotion updated successfully');
        this._router.navigate(['/promotions/manage']);
      },
      error: (err: Error) => {
        this._toastService.error(`Could not update promotion: ${getApiErrorMessage(err)}`);
        this.isLoading = false;
      },
    });
  }

  cancel(): void {
    this._router.navigate(['/promotions/manage']);
  }

  loadAvailableProducts(): void {
    this._productsService.getProducts().subscribe({
      next: (products) => {
        this.availableProducts = products;
      },
      error: (err: Error) => {
        this.productErrorMessage = err.message;
      },
    });
  }

  get selectableProducts(): ProductResponse[] {
    const associatedIds = new Set(this.associatedProducts.map((p) => p.id));
    return this.availableProducts.filter((p) => !associatedIds.has(p.id));
  }

  associateProduct(): void {
    const productId = this.productControl.value;
    if (!productId || this.isProductActionInProgress) return;
    this.isProductActionInProgress = true;
    this.productErrorMessage = null;
    this._promotionProductsService
      .associate({ promotionId: this.promotionId, productId })
      .subscribe({
        next: () => {
          this.productControl.setValue('');
          this._toastService.success('Product added to promotion');
          this.refreshAssociatedProducts();
        },
        error: (err: Error) => {
          this._toastService.error(`Could not add product: ${getApiErrorMessage(err)}`);
          this.isProductActionInProgress = false;
        },
      });
  }

  disassociateProduct(product: ProductSummaryResponse): void {
    if (this.isProductActionInProgress) return;
    this.isProductActionInProgress = true;
    this.productErrorMessage = null;
    this._promotionProductsService.disassociate(product.associationId).subscribe({
      next: () => {
        this._toastService.success('Product removed from promotion');
        this.refreshAssociatedProducts();
      },
      error: (err: Error) => {
        this._toastService.error(`Could not remove product: ${getApiErrorMessage(err)}`);
        this.isProductActionInProgress = false;
      },
    });
  }

  private refreshAssociatedProducts(): void {
    this._promotionsService.getPromotions({ includeAll: true }).subscribe({
      next: (promotions) => {
        const current = promotions.find((p) => p.id === this.promotionId);
        this.associatedProducts = current?.products ?? [];
        this.isProductActionInProgress = false;
      },
      error: (err: Error) => {
        this._toastService.error(`Could not refresh products: ${getApiErrorMessage(err)}`);
        this.isProductActionInProgress = false;
      },
    });
  }

  get name() { return this.form.get('name')!; }
  get discountPercentage() { return this.form.get('discountPercentage')!; }
  get validFrom() { return this.form.get('validFrom')!; }
  get validTo() { return this.form.get('validTo')!; }
}
