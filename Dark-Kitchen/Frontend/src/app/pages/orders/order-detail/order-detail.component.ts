import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { OrderDetailResponse } from '../../../../core/orders/models/order-detail-response.model';
import { OrdersService } from '../../../../core/orders/orders.service';
import { ErrorMessageComponent, SpinnerComponent } from '../../../components';
import { getDialCode } from '../../../components/phone-input/phone-rules';
import { OrderAction, OrderStatus } from '../../../enums';
import { ToastService } from '../../../ui-state/toast.service';
import { getApiErrorMessage } from '../../../utils/api-error.util';

interface ActionButton {
  label: string;
  action: OrderAction;
  classes: string;
}

@Component({
  selector: 'app-order-detail',
  standalone: true,
  imports: [CommonModule, RouterModule, ErrorMessageComponent, SpinnerComponent],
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
    private readonly _router: Router,
    private readonly _toastService: ToastService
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

  getAvailableActions(status: string): ActionButton[] {
    const primary = 'px-4 py-2 bg-gray-900 text-white text-sm font-medium rounded-md hover:bg-gray-700 transition-colors';
    const danger  = 'px-4 py-2 bg-red-600 text-white text-sm font-medium rounded-md hover:bg-red-700 transition-colors';
    const warning = 'px-4 py-2 bg-orange-500 text-white text-sm font-medium rounded-md hover:bg-orange-600 transition-colors';

    switch (status) {
      case OrderStatus.Pending:
        return [
          { label: 'Prepare',       action: OrderAction.Prepare,    classes: primary },
          { label: 'Cancel',        action: OrderAction.Cancel,     classes: danger  },
          { label: 'Delay',         action: OrderAction.Delay,      classes: warning },
        ];
      case OrderStatus.Prepared:
        return [
          { label: 'Dispatch',      action: OrderAction.Dispatch,   classes: primary },
        ];
      case OrderStatus.Delayed:
        return [
          { label: 'Prepare',       action: OrderAction.Prepare,    classes: primary },
          { label: 'Cancel',        action: OrderAction.Cancel,     classes: danger  },
        ];
      case OrderStatus.InTransit:
        return [
          { label: 'Deliver',       action: OrderAction.Deliver,    classes: primary },
          { label: 'Not delivered', action: OrderAction.NotDeliver, classes: danger  },
        ];
      default:
        return [];
    }
  }

  dialCode(iso: string): string {
    return getDialCode(iso);
  }

  changeState(action: OrderAction): void {
    this._ordersService.updateOrderState(this.orderId, { action }).subscribe({
      next: () => {
        this._toastService.success('Order status updated successfully');
        this.loadOrder(this.orderId);
      },
      error: (err: Error) => {
        this._toastService.error(`Could not update order: ${getApiErrorMessage(err)}`);
      },
    });
  }

  goBack(): void {
    this._router.navigate(['/orders']);
  }
}
