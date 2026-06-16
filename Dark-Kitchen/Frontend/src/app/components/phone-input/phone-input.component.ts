import { CommonModule } from '@angular/common';
import { Component, ElementRef, HostListener, Input } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { PHONE_COUNTRIES, PhoneCountry } from './phone-rules';

@Component({
  selector: 'app-phone-input',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './phone-input.component.html',
})
export class PhoneInputComponent {
  @Input({ required: true }) countryCodeControl!: FormControl;
  @Input({ required: true }) phoneControl!: FormControl;
  @Input({ required: true }) group!: FormGroup;

  readonly countries = PHONE_COUNTRIES;
  isOpen = false;

  constructor(private readonly _el: ElementRef) {}

  get selectedCountry(): PhoneCountry {
    return this.countries.find((c) => c.iso === this.countryCodeControl.value) ?? this.countries[0];
  }

  toggle(): void {
    this.isOpen = !this.isOpen;
  }

  select(country: PhoneCountry): void {
    this.countryCodeControl.setValue(country.iso);
    this.countryCodeControl.markAsDirty();
    this.countryCodeControl.markAsTouched();
    this.isOpen = false;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (!this._el.nativeElement.contains(event.target)) {
      this.isOpen = false;
    }
  }

  get showError(): boolean {
    const hasError = this.phoneControl.invalid || !!this.group.errors?.['phoneFormat'];
    return hasError && (this.phoneControl.touched || this.countryCodeControl.touched);
  }

  get errorMessage(): string {
    return this.selectedCountry.errorMessage;
  }
}
