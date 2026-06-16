import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateProductRequest, GetProductsRequest, ProductResponse, UpdateProductRequest } from './models';
import { ProductsApiRepositoryService } from './products-api-repository.service';

@Injectable({ providedIn: 'root' })
export class ProductsService {
  constructor(private readonly _repository: ProductsApiRepositoryService) {}

  createProduct(request: CreateProductRequest, images: File[]): Observable<ProductResponse> {
    return this._repository.create(request, images);
  }

  getProducts(request?: GetProductsRequest): Observable<ProductResponse[]> {
    return this._repository.getAll(request);
  }

  updateProduct(id: string, request: UpdateProductRequest, images?: File[]): Observable<ProductResponse> {
    return this._repository.update(id, request, images);
  }

  importProducts(importerName: string, dataFile: File, images?: File[]): Observable<ProductResponse[]> {
    return this._repository.importProducts(importerName, dataFile, images);
  }

  getProductImage(imageId: string): Observable<Blob> {
    return this._repository.getImage(imageId);
  }
}
