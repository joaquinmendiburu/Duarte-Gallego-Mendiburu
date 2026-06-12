import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { NgModule, provideAppInitializer } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { authInterceptor } from '../core/session/auth.interceptor';
import { initializeSession } from '../core/session/session.initializer';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';

@NgModule({
  declarations: [ AppComponent ],
  imports: [ BrowserModule, AppRoutingModule ],
  providers: [
    provideHttpClient(withInterceptors([authInterceptor])),
    provideAppInitializer(initializeSession),
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
