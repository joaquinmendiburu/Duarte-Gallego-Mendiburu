import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { SessionService } from '../../../core/session/session.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './navbar.component.html',
})
export class NavbarComponent implements OnInit {
  dropdownOpen = false;
  role: string | null = null;

  constructor(
    private readonly _sessionService: SessionService,
    private readonly _router: Router
  ) {}

  ngOnInit(): void {
    this.role = localStorage.getItem('role');
  }

  toggleDropdown(): void {
    this.dropdownOpen = !this.dropdownOpen;
  }

  logout(): void {
    this._sessionService.logout().subscribe({
      next: () => this._router.navigate(['/login']),
      error: () => {
        localStorage.removeItem('token');
        localStorage.removeItem('role');
        this._router.navigate(['/login']);
      },
    });
  }
}
