import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { NgModule, provideAppInitializer } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { initializeSession } from '../core/session/session.initializer';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { ToastComponent } from './components';
import { authInterceptor } from './interceptors/auth.interceptor';

@NgModule({
  declarations: [ AppComponent ],
  imports: [ BrowserModule, AppRoutingModule, ToastComponent ],
  providers: [
    provideHttpClient(withInterceptors([authInterceptor])),
    provideAppInitializer(initializeSession),
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
