import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { Router } from '@angular/router';
import { UsersService } from '../../../../core/users/users.service';
import { ErrorMessageComponent } from '../../../components/error-message/error-message.component';

function noWhitespaceValidator(control: AbstractControl): ValidationErrors | null {
  const value: string = control.value ?? '';
  return value.trim().length === 0 && value.length > 0 ? { whitespace: true } : null;
}

function passwordStrengthValidator(control: AbstractControl): ValidationErrors | null {
  const value: string = control.value ?? '';
  if (!value) return null;
  const valid =
    /[A-Z]/.test(value) &&
    /[a-z]/.test(value) &&
    /\d/.test(value) &&
    /[^A-Za-z0-9]/.test(value);
  return valid ? null : { passwordStrength: true };
}

function uruguayPhoneValidator(group: AbstractControl): ValidationErrors | null {
  const countryCode: string = group.get('countryCode')?.value ?? '';
  const phone: string = group.get('phone')?.value ?? '';
  if (countryCode === 'UY' && !/^09\d{7}$/.test(phone)) {
    return { uruguayPhone: true };
  }
  return null;
}

@Component({
  selector: 'app-add-user',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ErrorMessageComponent],
  templateUrl: './add-user.component.html',
})
export class AddUserComponent {
  form: FormGroup;
  isLoading = false;
  errorMessage: string | null = null;

  constructor(
    private readonly _usersService: UsersService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder
  ) {
    this.form = this._fb.group(
      {
        firstName: ['', [Validators.required, noWhitespaceValidator]],
        lastName: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(25)]],
        email: ['', [Validators.required, Validators.email]],
        countryCode: ['', [Validators.required, Validators.pattern(/^[A-Z]{2}$/)]],
        phone: ['', [Validators.required, Validators.pattern(/^\d{4,12}$/)]],
        password: ['', [Validators.required, Validators.minLength(15), Validators.maxLength(25), passwordStrengthValidator]],
        role: ['', Validators.required],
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
    const { firstName, lastName, email, countryCode, phone, password, role } = this.form.value;
    this._usersService.createUser({ firstName, lastName, email, countryCode, phone, password, role }).subscribe({
      next: () => this._router.navigate(['/users']),
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      },
    });
  }

  cancel(): void {
    this._router.navigate(['/users']);
  }

  get firstName() { return this.form.get('firstName')!; }
  get lastName() { return this.form.get('lastName')!; }
  get email() { return this.form.get('email')!; }
  get countryCode() { return this.form.get('countryCode')!; }
  get phone() { return this.form.get('phone')!; }
  get password() { return this.form.get('password')!; }
  get role() { return this.form.get('role')!; }
}
