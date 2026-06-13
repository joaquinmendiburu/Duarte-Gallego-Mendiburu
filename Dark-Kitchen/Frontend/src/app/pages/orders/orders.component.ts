import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { OrdersService } from '../../../core/orders/orders.service';
import { OrderSummaryResponse } from '../../../core/orders/models/order-summary-response.model';
import { GetOrdersRequest } from '../../../core/orders/models/get-orders-request.model';
import { OrderStatus } from '../../../core/models/enums';
import { ErrorMessageComponent } from '../../components/error-message/error-message.component';

function toDateString(d: Date): string {
  return d.toISOString().split('T')[0];
}

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ErrorMessageComponent],
  templateUrl: './orders.component.html',
})
export class OrdersComponent implements OnInit {
  orders: OrderSummaryResponse[] = [];
  isLoading = false;
  errorMessage: string | null = null;
  filterForm: FormGroup;

  readonly statusOptions = Object.values(OrderStatus);

  constructor(
    private readonly _ordersService: OrdersService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder
  ) {
    const today = new Date();
    const sevenDaysAgo = new Date();
    sevenDaysAgo.setDate(today.getDate() - 7);

    this.filterForm = this._fb.group({
      dateFrom: [toDateString(sevenDaysAgo), Validators.required],
      dateTo: [toDateString(today), Validators.required],
      status: [''],
      address: [''],
    });
  }

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.isLoading = true;
    this.errorMessage = null;
    const { dateFrom, dateTo, status, address } = this.filterForm.value;
    const request: GetOrdersRequest = {
      dateFrom,
      dateTo,
      status: status?.trim() || undefined,
      address: address?.trim() || undefined,
    };
    this._ordersService.getOrders(request).subscribe({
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
    if (this.filterForm.invalid) {
      this.filterForm.markAllAsTouched();
      return;
    }
    this.loadOrders();
  }

  onKeyEnter(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      this.search();
    }
  }

  viewDetail(order: OrderSummaryResponse): void {
    this._router.navigate(['/orders/detail', order.id]);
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
