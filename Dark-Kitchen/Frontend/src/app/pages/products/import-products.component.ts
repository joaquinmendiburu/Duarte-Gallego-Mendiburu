import { Component, OnDestroy, OnInit } from '@angular/core';
import { Subscription, forkJoin, switchMap, timer } from 'rxjs';
import { ImportersService } from '../../../core/importers/importers.service';
import { ImporterResponse } from '../../../core/importers/models/importer-response.model';
import { ProductResponse } from '../../../core/products/models';
import { ProductsService } from '../../../core/products/products.service';
import { ErrorMessageComponent } from '../../components';
import { ToastService } from '../../ui-state/toast.service';
import { getApiErrorMessage } from '../../utils/api-error.util';

@Component({
  selector: 'app-import-products',
  standalone: true,
  imports: [ErrorMessageComponent],
  templateUrl: './import-products.component.html',
})
export class ImportProductsComponent implements OnInit, OnDestroy {
  importers: ImporterResponse[] = [];
  selectedImporterName: string = '';
  dataFile: File | null = null;
  images: File[] = [];
  isLoading = false;
  importedCount: number | null = null;
  importedProducts: ProductResponse[] = [];
  errorMessage: string | null = null;

  productImages: Record<string, string[] | undefined> = {};
  loadingThumbnails = new Set<string>();
  selectedProduct: ProductResponse | null = null;
  loadingModalImages = false;
  currentImageIndex = 0;

  private _pollingSubscription: Subscription | null = null;

  constructor(
    private readonly _importersService: ImportersService,
    private readonly _productsService: ProductsService,
    private readonly _toastService: ToastService
  ) {}

  ngOnInit(): void {
    this._pollingSubscription = timer(0, 30000).pipe(
      switchMap(() => this._importersService.getImporters())
    ).subscribe((importers) => {
      this.importers = importers;
    });
  }

  ngOnDestroy(): void {
    this._pollingSubscription?.unsubscribe();
    Object.values(this.productImages).flat().forEach(url => { if (url) URL.revokeObjectURL(url); });
  }

  onDataFileChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.dataFile = input.files?.length ? input.files[0] : null;
  }

  onImagesChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.images = input.files ? Array.from(input.files) : [];
  }

  get selectedImporter(): ImporterResponse | null {
    return this.importers.find(i => i.dllName === this.selectedImporterName) ?? null;
  }

  submit(): void {
    if (!this.selectedImporterName || !this.dataFile || !this.images.length) return;
    this.isLoading = true;
    this.errorMessage = null;
    this.importedCount = null;
    this.importedProducts = [];
    Object.values(this.productImages).flat().forEach(url => { if (url) URL.revokeObjectURL(url); });
    this.productImages = {};
    this._productsService.importProducts(this.selectedImporterName, this.dataFile, this.images).subscribe({
      next: (products: ProductResponse[]) => {
        this.importedCount = products.length;
        this.importedProducts = products;
        this.isLoading = false;
        this._toastService.success(`Imported ${products.length} products successfully`);
        products.forEach(p => this.loadThumbnail(p));
      },
      error: (err: Error) => {
        this._toastService.error(`Could not import products: ${getApiErrorMessage(err)}`);
        this.isLoading = false;
      },
    });
  }

  openModal(product: ProductResponse): void {
    this.selectedProduct = product;
    this.currentImageIndex = 0;
    const existing = this.productImages[product.id] ?? [];
    if (!product.imageUrls.length || existing.length === product.imageUrls.length) return;
    this.loadingModalImages = true;
    const remaining = product.imageUrls.slice(existing.length);
    forkJoin(remaining.map(url => this._productsService.getProductImage(this.extractImageId(url)))).subscribe({
      next: (blobs) => {
        this.productImages[product.id] = [...existing, ...blobs.map(b => URL.createObjectURL(b))];
        this.loadingModalImages = false;
      },
      error: () => { this.loadingModalImages = false; },
    });
  }

  closeModal(): void {
    this.selectedProduct = null;
  }

  nextImage(): void {
    if (this.currentImageIndex < (this.productImages[this.selectedProduct!.id]?.length ?? 0) - 1) {
      this.currentImageIndex++;
    }
  }

  prevImage(): void {
    if (this.currentImageIndex > 0) this.currentImageIndex--;
  }

  private extractImageId(url: string): string {
    return url.split('/').pop()!;
  }

  private loadThumbnail(product: ProductResponse): void {
    if (!product.imageUrls.length || this.productImages[product.id]?.length) return;
    this.loadingThumbnails.add(product.id);
    this._productsService.getProductImage(this.extractImageId(product.imageUrls[0])).subscribe({
      next: (blob) => {
        this.productImages[product.id] = [URL.createObjectURL(blob)];
        this.loadingThumbnails.delete(product.id);
      },
      error: () => this.loadingThumbnails.delete(product.id),
    });
  }
}
