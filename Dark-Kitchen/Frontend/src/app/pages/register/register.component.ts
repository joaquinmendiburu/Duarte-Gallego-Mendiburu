import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ClientsService } from '../../../core/clients/clients.service';
import { SessionService } from '../../../core/session/session.service';
import { PhoneInputComponent } from '../../components';
import { phoneFormatValidator } from '../../components/phone-input/phone-rules';
import { ToastService } from '../../ui-state/toast.service';
import { getApiErrorMessage } from '../../utils/api-error.util';

function noWhitespaceValidator(control: AbstractControl): ValidationErrors | null {
  return control.value?.trim() === '' ? { whitespace: true } : null;
}

function passwordStrengthValidator(control: AbstractControl): ValidationErrors | null {
  const value: string = control.value ?? '';
  if (!value) return null;
  const hasUpper = /[A-Z]/.test(value);
  const hasLower = /[a-z]/.test(value);
  const hasDigit = /\d/.test(value);
  const hasSymbol = /[^A-Za-z0-9]/.test(value);
  return hasUpper && hasLower && hasDigit && hasSymbol ? null : { passwordStrength: true };
}

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, PhoneInputComponent],
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  form: FormGroup;
  isLoading = false;

  constructor(
    private readonly _fb: FormBuilder,
    private readonly _clientsService: ClientsService,
    private readonly _sessionService: SessionService,
    private readonly _router: Router,
    private readonly _toastService: ToastService
  ) {
    this.form = this._fb.group(
      {
        firstName: ['', [Validators.required, noWhitespaceValidator]],
        lastName: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(25)]],
        email: ['', [Validators.required, Validators.email]],
        countryCode: ['UY', [Validators.required, Validators.pattern(/^[A-Z]{2}$/)]],
        phone: ['', [Validators.required, Validators.pattern(/^\d{4,12}$/)]],
        password: ['', [Validators.required, Validators.minLength(15), Validators.maxLength(25), passwordStrengthValidator]],
      },
      { validators: phoneFormatValidator }
    );
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.isLoading = true;
    const { firstName, lastName, email, countryCode, phone, password } = this.form.value;
    this._clientsService.register({ firstName, lastName, email, countryCode, phone, password, role: 'Client' }).subscribe({
      next: () => {
        this._toastService.success('Account created successfully');
        this._sessionService.login({ email, password }).subscribe({
          next: () => this._router.navigate(['/home']),
          error: () => this._router.navigate(['/login']),
        });
      },
      error: (err: Error) => {
        this._toastService.error(`Registration failed: ${getApiErrorMessage(err)}`);
        this.isLoading = false;
      },
    });
  }

  get firstName() { return this.form.get('firstName')!; }
  get lastName()  { return this.form.get('lastName')!; }
  get email()     { return this.form.get('email')!; }
  get countryCode() { return this.form.get('countryCode')!; }
  get phone()     { return this.form.get('phone')!; }
  get password()  { return this.form.get('password')!; }
}
