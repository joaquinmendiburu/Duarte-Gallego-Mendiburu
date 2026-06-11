import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { OrdersService } from '../../../core/orders/orders.service';
import { OrderSummaryResponse } from '../../../core/orders/models/order-summary-response.model';
import { OrderStatus } from '../../../core/models/enums';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './orders.component.html',
})
export class OrdersComponent implements OnInit {
  orders: OrderSummaryResponse[] = [];
  isLoading = false;
  errorMessage: string | null = null;
  filterForm: FormGroup;
  orderStatusValues = Object.values(OrderStatus);

  constructor(
    private readonly _ordersService: OrdersService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder
  ) {
    const today = new Date();
    const weekAgo = new Date(today);
    weekAgo.setDate(today.getDate() - 7);

    this.filterForm = this._fb.group({
      dateFrom: [this._toDateString(weekAgo)],
      dateTo: [this._toDateString(today)],
      status: [''],
      address: [''],
    });
  }

  private _toDateString(date: Date): string {
    return date.toISOString().slice(0, 10);
  }

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.isLoading = true;
    this.errorMessage = null;
    const { dateFrom, dateTo, status, address } = this.filterForm.value;
    const request = {
      dateFrom: dateFrom?.trim() || undefined,
      dateTo: dateTo?.trim() || undefined,
      status: status || undefined,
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

  getStatusClasses(status: string): string[] {
    switch (status) {
      case OrderStatus.Pending:      return ['bg-gray-100', 'text-gray-600'];
      case OrderStatus.Prepared:     return ['bg-blue-100', 'text-blue-700'];
      case OrderStatus.InTransit:    return ['bg-yellow-100', 'text-yellow-700'];
      case OrderStatus.Delivered:    return ['bg-green-100', 'text-green-700'];
      case OrderStatus.Cancelled:
      case OrderStatus.NotDelivered: return ['bg-red-100', 'text-red-700'];
      case OrderStatus.Delayed:      return ['bg-orange-100', 'text-orange-700'];
      default:                       return ['bg-gray-100', 'text-gray-600'];
    }
  }

  getStatusLabel(status: string): string {
    switch (status) {
      case OrderStatus.Pending:      return 'Pending';
      case OrderStatus.Prepared:     return 'Prepared';
      case OrderStatus.InTransit:    return 'In transit';
      case OrderStatus.Delivered:    return 'Delivered';
      case OrderStatus.Cancelled:    return 'Cancelled';
      case OrderStatus.NotDelivered: return 'Not delivered';
      case OrderStatus.Delayed:      return 'Delayed';
      default:                       return status;
    }
  }
}
