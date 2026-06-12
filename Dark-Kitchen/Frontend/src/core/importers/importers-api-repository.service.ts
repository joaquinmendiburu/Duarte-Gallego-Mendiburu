import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiRepository } from '../services/api-repository';
import { ImporterResponse } from './models/importer-response.model';

@Injectable({ providedIn: 'root' })
export class ImportersApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super('/importers', http);
  }

  getAll(): Observable<ImporterResponse[]> {
    return this.get<ImporterResponse[]>();
  }
}
