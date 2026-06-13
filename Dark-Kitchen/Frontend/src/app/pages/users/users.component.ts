import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { UsersService } from '../../../core/users/users.service';
import { UserResponse } from '../../../core/users/models/user-response.model';
import { ErrorMessageComponent } from '../../components/error-message/error-message.component';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ErrorMessageComponent],
  templateUrl: './users.component.html',
})
export class UsersComponent implements OnInit {
  users: UserResponse[] = [];
  isLoading = false;
  errorMessage: string | null = null;
  showModal = false;
  modalMessage: string | null = null;
  showDeleteModal = false;
  userToDelete: UserResponse | null = null;
  filterForm: FormGroup;

  constructor(
    private readonly _usersService: UsersService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder
  ) {
    this.filterForm = this._fb.group({
      firstName: [''],
      lastName: [''],
    });
  }

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.isLoading = true;
    this.errorMessage = null;
    const { firstName, lastName } = this.filterForm.value;
    const request = {
      firstName: firstName?.trim() || undefined,
      lastName: lastName?.trim() || undefined,
    };
    this._usersService.getUsers(request).subscribe({
      next: (users) => {
        this.users = users;
        this.isLoading = false;
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      },
    });
  }

  search(): void {
    this.loadUsers();
  }

  onKeyEnter(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      this.search();
    }
  }

  editUser(user: UserResponse): void {
    this._usersService.updateUser(user.id, { firstName: user.firstName }).subscribe({
      next: () => this._router.navigate(['/users/edit', user.id], { state: { user } }),
      error: (err: Error) => {
        if (err.message.startsWith('SELF_MODIFICATION')) {
          this.modalMessage = err.message;
          this.showModal = true;
        } else {
          this._router.navigate(['/users/edit', user.id], { state: { user } });
        }
      },
    });
  }

  closeModal(): void {
    this.showModal = false;
    this.modalMessage = null;
  }

  confirmDelete(user: UserResponse): void {
    this.userToDelete = user;
    this.showDeleteModal = true;
  }

  closeDeleteModal(): void {
    this.showDeleteModal = false;
    this.userToDelete = null;
  }

  executeDelete(): void {
    if (!this.userToDelete) return;
    const user = this.userToDelete;
    this.closeDeleteModal();
    this.errorMessage = null;
    this._usersService.deleteUser(user.id).subscribe({
      next: () => this.loadUsers(),
      error: (err: Error) => {
        this.errorMessage = err.message;
      },
    });
  }
}
