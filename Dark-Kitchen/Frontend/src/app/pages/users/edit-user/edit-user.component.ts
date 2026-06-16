import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { UpdateUserRequest, UserResponse } from '../../../../core/users/models';
import { UsersService } from '../../../../core/users/users.service';
import { PhoneInputComponent } from '../../../components';
import { phoneFormatValidator } from '../../../components/phone-input/phone-rules';
import { ToastService } from '../../../ui-state/toast.service';
import { getApiErrorMessage } from '../../../utils/api-error.util';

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

function optionalMinLength(min: number) {
  return (control: AbstractControl): ValidationErrors | null => {
    const value: string = control.value ?? '';
    if (!value) return null;
    return value.length >= min ? null : { minlength: { requiredLength: min, actualLength: value.length } };
  };
}

function optionalMaxLength(max: number) {
  return (control: AbstractControl): ValidationErrors | null => {
    const value: string = control.value ?? '';
    if (!value) return null;
    return value.length <= max ? null : { maxlength: { requiredLength: max, actualLength: value.length } };
  };
}

@Component({
  selector: 'app-edit-user',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, PhoneInputComponent],
  templateUrl: './edit-user.component.html',
})
export class EditUserComponent implements OnInit {
  form: FormGroup;
  originalUser!: UserResponse;
  isLoading = false;

  constructor(
    private readonly _usersService: UsersService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder,
    private readonly _toastService: ToastService
  ) {
    this.form = this._fb.group(
      {
        firstName: ['', [Validators.required, noWhitespaceValidator]],
        lastName: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(25)]],
        email: ['', [Validators.required, Validators.email]],
        countryCode: ['UY', [Validators.required, Validators.pattern(/^[A-Z]{2}$/)]],
        phone: ['', [Validators.required, Validators.pattern(/^\d{4,12}$/)]],
        password: ['', [optionalMinLength(15), optionalMaxLength(25), passwordStrengthValidator]],
      },
      { validators: phoneFormatValidator }
    );
  }

  ngOnInit(): void {
    const user = history.state.user as UserResponse | undefined;
    if (!user) {
      this._router.navigate(['/users']);
      return;
    }
    this.originalUser = user;
    this.form.patchValue({
      firstName: user.firstName,
      lastName: user.lastName,
      email: user.email,
      countryCode: user.countryCode,
      phone: user.phone,
      password: '',
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const v = this.form.value;
    const o = this.originalUser;
    const request: UpdateUserRequest = {};

    if (v.firstName !== o.firstName) request.firstName = v.firstName;
    if (v.lastName !== o.lastName) request.lastName = v.lastName;
    if (v.email !== o.email) request.email = v.email;
    if (v.phone !== o.phone) {
      request.phone = v.phone;
      request.countryCode = v.countryCode;
    } else if (v.countryCode !== o.countryCode) {
      request.countryCode = v.countryCode;
    }
    if (v.password) request.password = v.password;

    if (Object.keys(request).length === 0) {
      this._router.navigate(['/users']);
      return;
    }

    this.isLoading = true;
    this._usersService.updateUser(o.id, request).subscribe({
      next: () => {
        this._toastService.success('User updated successfully');
        this._router.navigate(['/users']);
      },
      error: (err: Error) => {
        this._toastService.error(`Could not update user: ${getApiErrorMessage(err)}`);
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
}
