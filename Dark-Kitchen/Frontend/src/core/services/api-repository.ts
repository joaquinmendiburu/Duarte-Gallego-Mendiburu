import { HttpClient, HttpErrorResponse, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, retry } from 'rxjs/operators';
import { environment } from '../../environments/environment';

export abstract class ApiRepository {
  protected readonly fullEndpoint: string;

  private get headers() {
    return {
      headers: new HttpHeaders({
        accept: 'application/json',
        Authorization: localStorage.getItem('token') ?? '',
      }),
    };
  }

  constructor(
    protected readonly _endpoint: string,
    protected readonly _http: HttpClient
  ) {
    this.fullEndpoint = `${environment.apiUrl}/${_endpoint}`;
  }

  protected get<T>(extraPath = '', params?: HttpParams): Observable<T> {
    return this._http
      .get<T>(`${this.fullEndpoint}${extraPath}`, { ...this.headers, params })
      .pipe(retry(3), catchError((e) => this.handleError(e)));
  }

  protected post<T>(body: unknown, extraPath = ''): Observable<T> {
    return this._http
      .post<T>(`${this.fullEndpoint}${extraPath}`, body, this.headers)
      .pipe(retry(3), catchError((e) => this.handleError(e)));
  }

  protected put<T>(body: unknown, extraPath = ''): Observable<T> {
    return this._http
      .put<T>(`${this.fullEndpoint}${extraPath}`, body, this.headers)
      .pipe(retry(3), catchError((e) => this.handleError(e)));
  }

  protected patch<T>(body: unknown, extraPath = ''): Observable<T> {
    return this._http
      .patch<T>(`${this.fullEndpoint}${extraPath}`, body, this.headers)
      .pipe(retry(3), catchError((e) => this.handleError(e)));
  }

  protected delete<T>(extraPath = ''): Observable<T> {
    return this._http
      .delete<T>(`${this.fullEndpoint}${extraPath}`, this.headers)
      .pipe(retry(3), catchError((e) => this.handleError(e)));
  }

  // NO setear Content-Type — el browser lo agrega automáticamente con el boundary
  protected postForm<T>(formData: FormData, extraPath = ''): Observable<T> {
    return this._http
      .post<T>(`${this.fullEndpoint}${extraPath}`, formData, this.headers)
      .pipe(retry(3), catchError((e) => this.handleError(e)));
  }

  protected patchForm<T>(formData: FormData, extraPath = ''): Observable<T> {
    return this._http
      .patch<T>(`${this.fullEndpoint}${extraPath}`, formData, this.headers)
      .pipe(retry(3), catchError((e) => this.handleError(e)));
  }

  protected getBlob(extraPath = ''): Observable<Blob> {
    return this._http
      .get(`${this.fullEndpoint}${extraPath}`, { responseType: 'blob' })
      .pipe(retry(3), catchError((e) => this.handleError(e)));
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    let message = 'An unexpected error occurred';
    if (error.status === 0) {
      message = 'Network error — check your connection';
    } else if (error.error?.type) {
      message = `${error.error.type}: ${error.error.detail ?? error.message}`;
    } else if (error.message) {
      message = error.message;
    }
    return throwError(() => new Error(message));
  }
}
