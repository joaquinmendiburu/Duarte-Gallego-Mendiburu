import { Component, OnInit, OnDestroy } from '@angular/core';
import { ProductsService } from '../../../core/products/products.service';
import { ProductResponse } from '../../../core/products/models/product-response.model';
import { ImportersService } from '../../../core/importers/importers.service';
import { ImporterResponse } from '../../../core/importers/models/importer-response.model';
import { forkJoin, timer, Subscription, switchMap } from 'rxjs';
import { ErrorMessageComponent } from '../../components/error-message/error-message.component';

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

  productImages: { [productId: string]: string[] } = {};
  loadingThumbnails = new Set<string>();
  selectedProduct: ProductResponse | null = null;
  loadingModalImages = false;
  currentImageIndex = 0;

  private _pollingSubscription: Subscription | null = null;

  constructor(
    private readonly _importersService: ImportersService,
    private readonly _productsService: ProductsService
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
    Object.values(this.productImages).flat().forEach(url => URL.revokeObjectURL(url));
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
    Object.values(this.productImages).flat().forEach(url => URL.revokeObjectURL(url));
    this.productImages = {};
    this._productsService.importProducts(this.selectedImporterName, this.dataFile, this.images).subscribe({
      next: (products: ProductResponse[]) => {
        this.importedCount = products.length;
        this.importedProducts = products;
        this.isLoading = false;
        products.forEach(p => this.loadThumbnail(p));
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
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
