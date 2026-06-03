import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ProductsApiRepositoryService } from './products-api-repository.service';
import { CreateProductRequest } from './models/create-product-request.model';
import { UpdateProductRequest } from './models/update-product-request.model';
import { GetProductsRequest } from './models/get-products-request.model';
import { ProductResponse } from './models/product-response.model';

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

  getProductImage(id: string, index: number): Observable<Blob> {
    return this._repository.getImage(id, index);
  }
}
