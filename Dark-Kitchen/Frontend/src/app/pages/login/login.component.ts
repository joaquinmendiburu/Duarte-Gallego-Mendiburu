import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { SessionService } from '../../../core/session/session.service';
import { ToastService } from '../../ui-state/toast.service';
import { getApiErrorMessage } from '../../utils/api-error.util';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './login.component.html',
})
export class LoginComponent {
  form: FormGroup;
  isLoading = false;

  constructor(
    private readonly _fb: FormBuilder,
    private readonly _sessionService: SessionService,
    private readonly _toastService: ToastService,
    private readonly _router: Router
  ) {
    this.form = this._fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required],
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.isLoading = true;
    this._sessionService.login(this.form.value).subscribe({
      next: () => {
        this._toastService.success('Logged in successfully');
        this._router.navigate(['/home']);
      },
      error: (err: Error) => {
        this._toastService.error(`Login failed: ${getApiErrorMessage(err)}`);
        this.isLoading = false;
      },
    });
  }

  get email() { return this.form.get('email')!; }
  get password() { return this.form.get('password')!; }
}
