import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { OrdersService } from '../../../../core/orders/orders.service';
import { OrderDetailResponse } from '../../../../core/orders/models/order-detail-response.model';
import { OrderAction, OrderStatus } from '../../../../core/models/enums';

interface ActionButton {
  label: string;
  action: OrderAction;
  classes: string;
}

@Component({
  selector: 'app-order-detail',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './order-detail.component.html',
})
export class OrderDetailComponent implements OnInit {
  order: OrderDetailResponse | null = null;
  isLoading = false;
  errorMessage: string | null = null;
  private orderId = '';

  constructor(
    private readonly _ordersService: OrdersService,
    private readonly _route: ActivatedRoute,
    private readonly _router: Router
  ) {}

  ngOnInit(): void {
    const id = this._route.snapshot.paramMap.get('id') ?? '';
    this.orderId = id;
    this.loadOrder(id);
  }

  loadOrder(id: string): void {
    this.isLoading = true;
    this.errorMessage = null;
    this._ordersService.getOrderById(id).subscribe({
      next: (order) => {
        this.order = order;
        this.isLoading = false;
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      },
    });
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

  getAvailableActions(status: string): ActionButton[] {
    const primary = 'px-4 py-2 bg-gray-900 text-white text-sm font-medium rounded-md hover:bg-gray-700 transition-colors';
    const danger  = 'px-4 py-2 bg-red-600 text-white text-sm font-medium rounded-md hover:bg-red-700 transition-colors';
    const warning = 'px-4 py-2 bg-orange-500 text-white text-sm font-medium rounded-md hover:bg-orange-600 transition-colors';

    switch (status) {
      case OrderStatus.Pending:
        return [
          { label: 'Preparar',     action: OrderAction.Prepare,    classes: primary },
          { label: 'Cancelar',     action: OrderAction.Cancel,     classes: danger  },
          { label: 'Demorar',      action: OrderAction.Delay,      classes: warning },
        ];
      case OrderStatus.Prepared:
        return [
          { label: 'Despachar',    action: OrderAction.Dispatch,   classes: primary },
        ];
      case OrderStatus.Delayed:
        return [
          { label: 'Preparar',     action: OrderAction.Prepare,    classes: primary },
          { label: 'Cancelar',     action: OrderAction.Cancel,     classes: danger  },
        ];
      case OrderStatus.InTransit:
        return [
          { label: 'Entregar',     action: OrderAction.Deliver,    classes: primary },
          { label: 'No entregado', action: OrderAction.NotDeliver, classes: danger  },
        ];
      default:
        return [];
    }
  }

  changeState(action: OrderAction): void {
    this.errorMessage = null;
    this._ordersService.updateOrderState(this.orderId, { action }).subscribe({
      next: () => this.loadOrder(this.orderId),
      error: (err: Error) => {
        this.errorMessage = err.message;
      },
    });
  }

  goBack(): void {
    this._router.navigate(['/orders']);
  }
}
