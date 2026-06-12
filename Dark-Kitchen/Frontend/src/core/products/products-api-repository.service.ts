import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { catchError, retry } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import { ApiRepository } from '../services/api-repository';
import { environment } from '../../environments/environment';
import { SessionService } from '../session/session.service';
import { CreateProductRequest } from './models/create-product-request.model';
import { GetProductsRequest } from './models/get-products-request.model';
import { ProductResponse } from './models/product-response.model';
import { UpdateProductRequest } from './models/update-product-request.model';

@Injectable({ providedIn: 'root' })
export class ProductsApiRepositoryService extends ApiRepository {
  private readonly _session = inject(SessionService);

  constructor(http: HttpClient) {
    super('/products', http);
  }

  create(request: CreateProductRequest, images: File[]): Observable<ProductResponse> {
    const formData = new FormData();
    Object.entries(request).forEach(([key, val]) => formData.append(key, String(val)));
    images.forEach((img) => formData.append('images', img, img.name));
    return this.postForm<ProductResponse>(formData);
  }

  getAll(request?: GetProductsRequest): Observable<ProductResponse[]> {
    let params = new HttpParams();
    if (request?.category) {
      request.category.forEach((c) => (params = params.append('category', c)));
    }
    if (request?.productLine) params = params.set('productLine', request.productLine);
    if (request?.name) params = params.set('name', request.name);
    if (request?.code) params = params.set('code', request.code);
    if (request?.isActive !== undefined) params = params.set('isActive', String(request.isActive));
    return this.get<ProductResponse[]>('', params);
  }

  update(id: string, request: UpdateProductRequest, images?: File[]): Observable<ProductResponse> {
    const formData = new FormData();
    Object.entries(request).forEach(([key, val]) => formData.append(key, String(val)));
    images?.forEach((img) => formData.append('images', img, img.name));
    return this.patchForm<ProductResponse>(formData, `/${id}`);
  }

  importProducts(importerName: string, dataFile: File, images?: File[]): Observable<ProductResponse[]> {
    const formData = new FormData();
    formData.append('importerName', importerName);
    formData.append('dataFile', dataFile, dataFile.name);
    images?.forEach((img) => formData.append('images', img, img.name));
    return this.postForm<ProductResponse[]>(formData, '/imports');
  }

  getImage(imageId: string): Observable<Blob> {
    const token = this._session.currentToken ?? '';
    return this._http
      .get(`${environment.apiUrl}/api/v1/product-images/${imageId}`, {
        headers: new HttpHeaders({ accept: 'image/jpeg', Authorization: `Bearer ${token}` }),
        responseType: 'blob',
      })
      .pipe(retry(3), catchError((e) => this.handleError(e)));
  }
}
