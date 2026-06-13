import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule,FormBuilder, FormGroup } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { ProductsService } from '../../../core/products/products.service';
import { ProductResponse } from '../../../core/products/models/product-response.model';
import { ErrorMessageComponent } from '../../components/error-message/error-message.component';

@Component({
  selector: 'app-manage-products',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ErrorMessageComponent],
  templateUrl: './manage-products.component.html',
})
export class ManageProductsComponent implements OnInit{
  products: ProductResponse[] = [];
  categories: string[] = [];
  productLines: string[] = [];
  isLoading = false;
  errorMessage: string | null = null;
  filterForm: FormGroup;

  constructor(
    private readonly _productsService: ProductsService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder,
  ) {
    this.filterForm = this._fb.group({
      name: [''],
      code: [''],
      category: [[]],
      productLine: [''],
      isActive: [''],
    });
  }

  ngOnInit(): void {
    this.loadAllProducts();
  }

  loadAllProducts(): void {
    this.isLoading = true;
    this.errorMessage = null;

    this._productsService.getProducts().subscribe({
      next: (products) => {
        this.products = products;
        this.categories = [...new Set(products.map((p) => p.category))];
        this.productLines = [...new Set(products.map((p) => p.productLine))];
        this.isLoading = false;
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
    const { name, code, category, productLine, isActive } = this.filterForm.value;
    const request = {
      name: name?.trim() || undefined,
      code: code?.trim() || undefined,
      category: category?.length ? category : undefined,
      productLine: productLine ? productLine : undefined,
      isActive: isActive === '' ? undefined : isActive === 'true',
    };
    this._productsService.getProducts(request).subscribe({
      next: (products) => {
        this.products = products;
        this.categories = [...new Set([...this.categories, ...products.map((p) => p.category)])];
        this.productLines = [...new Set([...this.productLines, ...products.map((p) => p.productLine)])];
        this.isLoading = false;
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      }
    });
  }

  search(): void {
    this.loadProducts();
  }

  onKeyEnter(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      this.search();
    }
  }

  isCategorySelected(category: string): boolean {
    return this.filterForm.get('category')?.value?.includes(category) ?? false;
  }

  toggleCategory(category: string): void {
    const currentCategories = this.filterForm.get('category')?.value || [];
    if (currentCategories.includes(category)) {
      this.filterForm.get('category')?.setValue(currentCategories.filter((c: string) => c !== category));
    } else {
      this.filterForm.get('category')?.setValue([...currentCategories, category]);
    }
  }

  editProduct(product: ProductResponse): void {
    this._router.navigate(['/products/manage/edit', product.id], { state: { product } });
  }
}
