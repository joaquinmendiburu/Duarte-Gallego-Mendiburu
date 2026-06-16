import { CommonModule } from '@angular/common';
import { Component, ElementRef, HostListener, Input, forwardRef } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

@Component({
  selector: 'app-multi-select',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './multi-select.component.html',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => MultiSelectComponent),
      multi: true,
    },
  ],
})
export class MultiSelectComponent implements ControlValueAccessor {
  @Input() options: string[] = [];
  @Input() label = '';
  @Input() placeholder = 'All';
  @Input() emptyMessage = 'No options.';

  value: string[] = [];
  open = false;
  disabled = false;

  private _onChange: (value: string[]) => void = () => {};
  private _onTouched: () => void = () => {};

  constructor(private readonly _el: ElementRef) {}

  get displayLabel(): string {
    if (!this.value.length) return this.placeholder;
    if (this.value.length === 1) return this.value[0];
    return `${this.value.length} selected`;
  }

  toggleDropdown(): void {
    if (this.disabled) return;
    this.open = !this.open;
  }

  isSelected(option: string): boolean {
    return this.value.includes(option);
  }

  toggle(option: string): void {
    const next = [...this.value];
    const index = next.indexOf(option);
    if (index >= 0) {
      next.splice(index, 1);
    } else {
      next.push(option);
    }
    this.value = next;
    this._onChange(next);
    this._onTouched();
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (!this._el.nativeElement.contains(event.target)) {
      this.open = false;
    }
  }

  writeValue(value: string[] | null): void {
    this.value = value ?? [];
  }

  registerOnChange(fn: (value: string[]) => void): void {
    this._onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this._onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }
}
