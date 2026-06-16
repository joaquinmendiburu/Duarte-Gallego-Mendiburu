import { AbstractControl, ValidationErrors } from '@angular/forms';

export interface PhoneCountry {
  iso: string;
  dialCode: string;
  flag: string;
  name: string;
  pattern: RegExp;
  errorMessage: string;
  placeholder: string;
}

export const PHONE_COUNTRIES: PhoneCountry[] = [
  {
    iso: 'UY',
    dialCode: '+598',
    flag: '\u{1F1FA}\u{1F1FE}',
    name: 'Uruguay',
    pattern: /^09\d{7}$/,
    errorMessage: 'Invalid phone format (Uruguay: 9 digits starting with 09)',
    placeholder: '099123456',
  },
  {
    iso: 'AR',
    dialCode: '+54',
    flag: '\u{1F1E6}\u{1F1F7}',
    name: 'Argentina',
    pattern: /^9\d{10}$/,
    errorMessage: 'Invalid phone format (Argentina: 10 digits starting with 9)',
    placeholder: '91112345678',
  },
];

export function getDialCode(iso: string): string {
  return PHONE_COUNTRIES.find((c) => c.iso === iso)?.dialCode ?? iso;
}

export function phoneFormatValidator(group: AbstractControl): ValidationErrors | null {
  const countryCode: string = group.get('countryCode')?.value ?? '';
  const phone: string = group.get('phone')?.value ?? '';
  const country = PHONE_COUNTRIES.find((c) => c.iso === countryCode);
  if (country && phone && !country.pattern.test(phone)) {
    return { phoneFormat: true };
  }
  return null;
}
