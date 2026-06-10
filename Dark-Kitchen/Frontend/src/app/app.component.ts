
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { environment } from '../environments/environment';

@Component({
  selector: 'app-root',
  template: `
    <h1>Backend connectivity testt</h1>
    <p><strong>GET</strong> {{ requestUrl }}</p>
    <ng-container *ngIf="error; else success">
      <pre style="color: #b00020; white-space: pre-wrap;">{{ error }}</pre>
    </ng-container>
    <ng-template #success>
      <ng-container *ngIf="response !== null; else loading">
        <pre style="background: #f4f4f4; padding: 12px; border-radius: 6px;">{{
          response | json
        }}</pre>
      </ng-container>
      <ng-template #loading><p>Loading…</p></ng-template>
    </ng-template>
    <router-outlet />
  `,
  standalone: false,
  styles: [],
})
export class AppComponent implements OnInit {
  private readonly http = inject(HttpClient);
  title = 'Frontend';
  readonly requestUrl = `${environment.apiUrl}/delivery-types`;
  response: unknown = null;
  error: string | null = null;

  // ngOnInit(): void {
  //   this.http.get('/api/v1/delivery-types').subscribe({
  //     next: (data) => (this.response = data),
  //     error: (err: HttpErrorResponse) =>
  //       (this.error = `${err.status} ${err.statusText} → ${err.message}`),
  //   });
  // }

  ngOnInit(): void {
    this.http.get(this.requestUrl).subscribe({
      next: data => (this.response = data),
      error: (err: HttpErrorResponse) =>
        (this.error = `${err.status} ${err.statusText} → ${err.message}`),
    });
  }
}
