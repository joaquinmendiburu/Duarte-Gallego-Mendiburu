import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { Subscription } from 'rxjs';
import { SessionService } from '../../../core/session/session.service';
import { NavbarComponent } from '../navbar/navbar.component';
import { SidebarComponent } from '../sidebar/sidebar.component';

@Component({
  selector: 'app-base',
  standalone: true,
  imports: [RouterOutlet, SidebarComponent, NavbarComponent],
  templateUrl: './base.component.html',
})
export class BaseComponent implements OnInit, OnDestroy {
  private _sessionSub?: Subscription;

  constructor(
    private readonly _sessionService: SessionService,
    private readonly _router: Router
  ) {}

  ngOnInit(): void {
    this._sessionSub = this._sessionService.sessionInvalidated$.subscribe(() => {
      this._sessionService.clearSession();
      this._router.navigate(['/login']);
    });
  }

  ngOnDestroy(): void {
    this._sessionSub?.unsubscribe();
  }
}
