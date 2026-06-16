import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { SessionService } from '../../../core/session/session.service';
import { CartService } from '../../ui-state/cart.service';
import { ToastService } from '../../ui-state/toast.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './navbar.component.html',
})
export class NavbarComponent implements OnInit, OnDestroy {
  dropdownOpen = false;
  role: string | null = null;
  isClient = false;
  cartItemCount = 0;
  private _cartSub?: Subscription;

  constructor(
    private readonly _sessionService: SessionService,
    private readonly _router: Router,
    private readonly _cartService: CartService,
    private readonly _toastService: ToastService
  ) {}

  ngOnInit(): void {
    this.role = this._sessionService.currentRole;
    this.isClient = this.role === 'Client';
    if (this.isClient) {
      this._cartService.reload();
      this._cartSub = this._cartService.userCart$.subscribe(map => {
        this.cartItemCount = Array.from(map.values()).reduce((acc, i) => acc + i.quantity, 0);
      });
    }
  }

  ngOnDestroy(): void {
    this._cartSub?.unsubscribe();
  }

  toggleDropdown(): void {
    this.dropdownOpen = !this.dropdownOpen;
  }

  openCart(): void {
    this._router.navigate(['/my-cart']);
  }

  logout(): void {
    this._sessionService.logout().subscribe({
      next: () => {
        this._toastService.success('Logged out successfully');
        this._router.navigate(['/login']);
      },
      error: () => {
        this._sessionService.clearSession();
        this._router.navigate(['/login']);
      },
    });
  }
}
