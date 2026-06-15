import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { Subscription } from 'rxjs';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { NavbarComponent } from '../navbar/navbar.component';
import { SessionService } from '../../../core/session/session.service';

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
      this._sessionService.invalidateSession();
      this._router.navigate(['/login']);
    });
  }

  ngOnDestroy(): void {
    this._sessionSub?.unsubscribe();
  }
}
