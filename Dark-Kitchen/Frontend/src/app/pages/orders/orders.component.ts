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
    this.filterForm = this._fb.group({
      dateFrom: [''],
      dateTo: [''],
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
      case OrderStatus.Pending:      return 'Pendiente';
      case OrderStatus.Prepared:     return 'Preparado';
      case OrderStatus.InTransit:    return 'En camino';
      case OrderStatus.Delivered:    return 'Entregado';
      case OrderStatus.Cancelled:    return 'Cancelado';
      case OrderStatus.NotDelivered: return 'No entregado';
      case OrderStatus.Delayed:      return 'Demorado';
      default:                       return status;
    }
  }
}
