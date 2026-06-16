import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { ToastService } from '../../ui-state/toast.service';

@Component({
  selector: 'app-toast',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './toast.component.html',
})
export class ToastComponent {
  constructor(public readonly toastService: ToastService) {}
}
