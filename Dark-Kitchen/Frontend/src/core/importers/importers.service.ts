import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ImportersApiRepositoryService } from './importers-api-repository.service';
import { ImporterResponse } from './models/importer-response.model';

@Injectable({ providedIn: 'root' })
export class ImportersService {
  constructor(private readonly _repository: ImportersApiRepositoryService) {}

  getImporters(): Observable<ImporterResponse[]> {
    return this._repository.getAll();
  }
}
