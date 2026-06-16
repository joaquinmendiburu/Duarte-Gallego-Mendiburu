import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { UserResponse } from '../../../core/users/models';
import { UsersService } from '../../../core/users/users.service';
import { ErrorMessageComponent, SpinnerComponent } from '../../components';
import { getDialCode } from '../../components/phone-input/phone-rules';
import { ToastService } from '../../ui-state/toast.service';
import { getApiErrorMessage } from '../../utils/api-error.util';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ErrorMessageComponent, SpinnerComponent],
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
    private readonly _fb: FormBuilder,
    private readonly _toastService: ToastService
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

  dialCode(iso: string): string {
    return getDialCode(iso);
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
    this._usersService.deleteUser(user.id).subscribe({
      next: () => {
        this._toastService.success('User deleted successfully');
        this.loadUsers();
      },
      error: (err: Error) => {
        this._toastService.error(`Could not delete user: ${getApiErrorMessage(err)}`);
      },
    });
  }
}
