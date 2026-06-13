import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ClientsService } from '../../../core/clients/clients.service';
import { SessionService } from '../../../core/session/session.service';
import { ErrorMessageComponent } from '../../components/error-message/error-message.component';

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

function uruguayPhoneValidator(group: AbstractControl): ValidationErrors | null {
  const countryCode: string = group.get('countryCode')?.value ?? '';
  const phone: string = group.get('phone')?.value ?? '';
  if (countryCode === 'UY' && phone && !/^09\d{7}$/.test(phone)) {
    return { uruguayPhone: true };
  }
  return null;
}

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ErrorMessageComponent],
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  form: FormGroup;
  errorMessage: string | null = null;
  isLoading = false;

  constructor(
    private readonly _fb: FormBuilder,
    private readonly _clientsService: ClientsService,
    private readonly _sessionService: SessionService,
    private readonly _router: Router
  ) {
    this.form = this._fb.group(
      {
        firstName: ['', [Validators.required, noWhitespaceValidator]],
        lastName: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(25)]],
        email: ['', [Validators.required, Validators.email]],
        countryCode: ['', [Validators.required, Validators.pattern(/^[A-Z]{2}$/)]],
        phone: ['', [Validators.required, Validators.pattern(/^\d{4,12}$/)]],
        password: ['', [Validators.required, Validators.minLength(15), Validators.maxLength(25), passwordStrengthValidator]],
      },
      { validators: uruguayPhoneValidator }
    );
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.isLoading = true;
    this.errorMessage = null;
    const { firstName, lastName, email, countryCode, phone, password } = this.form.value;
    this._clientsService.register({ firstName, lastName, email, countryCode, phone, password, role: 'Client' }).subscribe({
      next: () => {
        this._sessionService.login({ email, password }).subscribe({
          next: () => this._router.navigate(['/home']),
          error: () => this._router.navigate(['/login']),
        });
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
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
