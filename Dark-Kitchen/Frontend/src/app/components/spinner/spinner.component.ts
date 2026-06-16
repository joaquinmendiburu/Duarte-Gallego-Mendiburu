import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';

type SpinnerSize = 'sm' | 'md' | 'lg' | 'xl';
type SpinnerColor = 'gray' | 'white' | 'dark';

@Component({
  selector: 'app-spinner',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './spinner.component.html',
})
export class SpinnerComponent {
  @Input() size: SpinnerSize = 'md';
  @Input() color: SpinnerColor = 'gray';
  @Input() label?: string;
  @Input() centered = false;

  get containerClasses(): string {
    return this.centered
      ? 'flex flex-col items-center justify-center gap-3 w-full min-h-[50vh]'
      : 'inline-flex items-center gap-2';
  }

  get svgClasses(): string {
    const sizes: Record<SpinnerSize, string> = {
      sm: 'w-4 h-4',
      md: 'w-6 h-6',
      lg: 'w-8 h-8',
      xl: 'w-12 h-12',
    };
    const colors: Record<SpinnerColor, string> = {
      gray: 'text-gray-500',
      white: 'text-white',
      dark: 'text-[#111827]',
    };
    return `${sizes[this.size]} ${colors[this.color]}`;
  }
}
