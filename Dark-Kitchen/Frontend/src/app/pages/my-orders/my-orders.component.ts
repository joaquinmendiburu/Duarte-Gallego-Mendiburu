import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ClientsService } from '../../../core/clients/clients.service';
import { ClientOrderSummaryResponse } from '../../../core/clients/models';
import { SessionService } from '../../../core/session/session.service';
import { ErrorMessageComponent, SpinnerComponent } from '../../components';
import { OrderStatus } from "../../enums";

@Component({
  selector: 'app-my-orders',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ErrorMessageComponent, RouterLink, SpinnerComponent],
  templateUrl: './my-orders.component.html',
})
export class MyOrdersComponent implements OnInit {
  orders: ClientOrderSummaryResponse[] = [];
  isLoading = false;
  errorMessage: string | null = null;
  noUserId = false;
  filterForm: FormGroup;

  readonly statusOptions = Object.values(OrderStatus);

  constructor(
    private readonly _clientsService: ClientsService,
    private readonly _sessionService: SessionService,
    private readonly _fb: FormBuilder
  ) {
    this.filterForm = this._fb.group({
      status: [''],
      dateFrom: [''],
      dateTo: [''],
    });
  }

  ngOnInit(): void {
    if (!this._sessionService.currentUserId) {
      this.noUserId = true;
      return;
    }
    this.loadOrders();
  }

  loadOrders(): void {
    const userId = this._sessionService.currentUserId!;
    this.isLoading = true;
    this.errorMessage = null;
    const { status, dateFrom, dateTo } = this.filterForm.value;
    const request = {
      status: status || undefined,
      dateFrom: dateFrom || undefined,
      dateTo: dateTo || undefined,
    };
    this._clientsService.getClientOrders(userId, request).subscribe({
      next: (orders) => {
        this.orders = orders;
        this.isLoading = false;
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      },
    });
  }

  search(): void {
    this.loadOrders();
  }

  onKeyEnter(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      this.search();
    }
  }

  getStatusClasses(status: string): string {
    switch (status) {
      case 'Pending':      return 'bg-gray-100 text-gray-600';
      case 'Prepared':     return 'bg-blue-100 text-blue-700';
      case 'InTransit':    return 'bg-yellow-100 text-yellow-700';
      case 'Delivered':    return 'bg-green-100 text-green-700';
      case 'Cancelled':
      case 'NotDelivered': return 'bg-red-100 text-red-700';
      case 'Delayed':      return 'bg-orange-100 text-orange-700';
      default:             return 'bg-gray-100 text-gray-600';
    }
  }

  getStatusLabel(status: string): string {
    switch (status) {
      case 'InTransit':    return 'In transit';
      case 'NotDelivered': return 'Not delivered';
      default:             return status;
    }
  }
}
