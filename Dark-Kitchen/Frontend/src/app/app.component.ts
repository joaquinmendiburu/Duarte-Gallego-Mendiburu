import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `<router-outlet />
    <app-toast />`,
  standalone: false,
})
export class AppComponent {}
