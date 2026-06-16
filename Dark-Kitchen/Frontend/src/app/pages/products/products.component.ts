import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Subscription, forkJoin } from 'rxjs';
import { ProductResponse } from '../../../core/products/models';
import { ProductsService } from '../../../core/products/products.service';
import { SessionService } from '../../../core/session/session.service';
import { ErrorMessageComponent } from '../../components';
import { CartItem, CartService } from '../../ui-state/cart.service';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ErrorMessageComponent],
  templateUrl: './products.component.html',
})
export class ProductsComponent implements OnInit, OnDestroy {
  products: ProductResponse[] = [];
  categories: string[] = [];
  productLines: string[] = [];
  isLoading = false;
  errorMessage: string | null = null;
  filterForm: FormGroup;

  productImages: Record<string, string[] | undefined> = {};
  loadingThumbnails = new Set<string>();
  selectedProduct: ProductResponse | null = null;
  loadingModalImages = false;
  currentImageIndex = 0;

  isClient = false;
  cartItemsMap: Map<string, CartItem> = new Map();
  categoryDropdownOpen = false;
  private _cartSub?: Subscription;

  constructor(
    private readonly _productsService: ProductsService,
    private readonly _fb: FormBuilder,
    private readonly _cartService: CartService,
    private readonly _sessionService: SessionService
  ) {
    this.filterForm = this._fb.group({
      name: [''],
      category: [[] as string[]],
      productLine: [''],
      isActive: [true],
    });
  }

  ngOnInit(): void {
    this.isClient = this._sessionService.currentRole === 'Client';
    if (this.isClient) {
      this._cartSub = this._cartService.userCart$.subscribe(map => {
        this.cartItemsMap = map;
      });
    }
    this.loadAllProducts();
  }

  ngOnDestroy(): void {
    Object.values(this.productImages).flat().forEach(url => { if (url) URL.revokeObjectURL(url); });
    this._cartSub?.unsubscribe();
  }

  loadAllProducts(): void {
    this.isLoading = true;
    this.errorMessage = null;
    this._productsService.getProducts({ isActive: true }).subscribe({
      next: (products) => {
        this.products = products;
        this.categories = [...new Set(products.map((p) => p.category))];
        this.productLines = [...new Set(products.map((p) => p.productLine))];
        this.isLoading = false;
        this.loadFirstImages(products);
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      }
    });
  }

  loadProducts(): void {
    this.isLoading = true;
    this.errorMessage = null;
    const { name, category, productLine, isActive } = this.filterForm.value;
    const request = {
      name: name?.trim() || undefined,
      category: category?.length ? category : undefined,
      productLine: productLine ? productLine : undefined,
      isActive: isActive,
    };
    this._productsService.getProducts(request).subscribe({
      next: (products) => {
        this.products = products;
        this.categories = [...new Set([...this.categories, ...products.map((p) => p.category)])];
        this.productLines = [...new Set([...this.productLines, ...products.map((p) => p.productLine)])];
        this.isLoading = false;
        this.loadFirstImages(products);
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      }
    });
  }

  private extractImageId(url: string): string {
    return url.split('/').pop()!;
  }

  private loadFirstImages(products: ProductResponse[]): void {
    products.forEach(product => {
      if (!product.imageUrls.length || this.productImages[product.id]) return;
      this.loadingThumbnails.add(product.id);
      this._productsService.getProductImage(this.extractImageId(product.imageUrls[0])).subscribe({
        next: (blob) => {
          this.productImages[product.id] = [URL.createObjectURL(blob)];
          this.loadingThumbnails.delete(product.id);
        },
        error: () => {
          this.loadingThumbnails.delete(product.id);
        }
      });
    });
  }

  openModal(product: ProductResponse): void {
    this.selectedProduct = product;
    this.currentImageIndex = 0;
    const loaded = this.productImages[product.id]?.length ?? 0;
    if (loaded >= product.imageUrls.length) return;
    this.loadingModalImages = true;
    const remaining = product.imageUrls.slice(loaded);
    forkJoin(remaining.map(url => this._productsService.getProductImage(this.extractImageId(url)))).subscribe({
      next: (blobs) => {
        const newUrls = blobs.map(blob => URL.createObjectURL(blob));
        this.productImages[product.id] = [...(this.productImages[product.id] ?? []), ...newUrls];
        this.loadingModalImages = false;
      },
      error: () => {
        this.loadingModalImages = false;
      }
    });
  }

  closeModal(): void {
    this.selectedProduct = null;
    this.currentImageIndex = 0;
  }

  nextImage(): void {
    if (!this.selectedProduct) return;
    const total = this.productImages[this.selectedProduct.id]?.length ?? 0;
    if (this.currentImageIndex < total - 1) this.currentImageIndex++;
  }

  prevImage(): void {
    if (this.currentImageIndex > 0) this.currentImageIndex--;
  }

  addToCart(product: ProductResponse): void {
    this._cartService.add(product);
  }

  increaseCart(product: ProductResponse): void {
    this._cartService.increase(product.code);
  }

  decreaseCart(product: ProductResponse): void {
    this._cartService.decrease(product.code);
  }

  removeFromCart(product: ProductResponse): void {
    this._cartService.remove(product.code);
  }

  getCartQty(product: ProductResponse): number {
    return this.cartItemsMap.get(product.code)?.quantity ?? 0;
  }

  get selectedCategories(): string[] {
    return (this.filterForm.get('category')?.value as string[]) ?? [];
  }

  get categoryLabel(): string {
    const selected = this.selectedCategories;
    if (!selected.length) return 'All Categories';
    if (selected.length === 1) return selected[0];
    return `${selected.length} selected`;
  }

  toggleCategoryDropdown(): void {
    this.categoryDropdownOpen = !this.categoryDropdownOpen;
  }

  isCategorySelected(category: string): boolean {
    return this.selectedCategories.includes(category);
  }

  toggleCategory(category: string): void {
    const control = this.filterForm.get('category');
    const selected = [...this.selectedCategories];
    const index = selected.indexOf(category);
    if (index >= 0) {
      selected.splice(index, 1);
    } else {
      selected.push(category);
    }
    control?.setValue(selected);
  }

  search(): void {
    this.loadProducts();
  }

  onKeyEnter(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      this.search();
    }
  }
}
