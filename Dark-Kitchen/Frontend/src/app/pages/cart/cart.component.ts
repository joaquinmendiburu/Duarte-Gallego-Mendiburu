import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Subscription } from 'rxjs';
import { DeliveryTypesService } from '../../../core/delivery-types/delivery-types.service';
import { DeliveryTypeResponse } from '../../../core/delivery-types/models';
import { OrdersService } from '../../../core/orders/orders.service';
import { PromotionResponse } from '../../../core/promotions/models';
import { PromotionsService } from '../../../core/promotions/promotions.service';
import { ErrorMessageComponent } from '../../components';
import { CartItem, CartService } from '../../ui-state/cart.service';
import { ToastService } from '../../ui-state/toast.service';
import { getApiErrorMessage } from '../../utils/api-error.util';

const IVA_RATE = 0.22;

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, ErrorMessageComponent],
  templateUrl: './cart.component.html',
})
export class CartComponent implements OnInit, OnDestroy {
  cartItems: CartItem[] = [];
  deliveryTypes: DeliveryTypeResponse[] = [];
  promotions: PromotionResponse[] = [];
  selectedDeliveryTypeName: string | null = null;
  address = { street: '', doorNumber: '', apartment: '' };
  isPlacingOrder = false;
  pageErrorMessage: string | null = null;
  private _cartSub?: Subscription;

  constructor(
    private readonly _cartService: CartService,
    private readonly _ordersService: OrdersService,
    private readonly _deliveryTypesService: DeliveryTypesService,
    private readonly _promotionsService: PromotionsService,
    private readonly _router: Router,
    private readonly _toastService: ToastService
  ) {}

  ngOnInit(): void {
    this._cartSub = this._cartService.userCart$.subscribe(map => {
      this.cartItems = Array.from(map.values());
    });
    const today = new Date().toISOString().split('T')[0];
    this._deliveryTypesService.getDeliveryTypes().subscribe({
      next: (types) => { this.deliveryTypes = types.filter(t => t.isActive); },
      error: () => { this.pageErrorMessage = 'Failed to load delivery types.'; }
    });
    this._promotionsService.getPromotions({ date: today, includeAll: false }).subscribe({
      next: (promotions) => { this.promotions = promotions; },
      error: () => {}
    });
  }

  ngOnDestroy(): void {
    this._cartSub?.unsubscribe();
  }

  get subtotal(): number {
    return this._cartService.getSubtotal();
  }

  get discount(): number {
    return this.cartItems.reduce((sum, item) => {
      const bestPct = this.promotions
        .filter(p => p.products.some(prod => prod.code === item.product.code))
        .reduce((max, p) => Math.max(max, p.discountPercentage), 0);
      return sum + item.product.price * item.quantity * bestPct / 100;
    }, 0);
  }

  get subtotalAfterDiscount(): number {
    return this.subtotal - this.discount;
  }

  get ivaAmount(): number {
    return this.subtotalAfterDiscount * IVA_RATE;
  }

  get selectedDeliveryType(): DeliveryTypeResponse | null {
    return this.deliveryTypes.find(dt => dt.name === this.selectedDeliveryTypeName) ?? null;
  }

  get shippingCost(): number | null {
    return this.selectedDeliveryType?.shippingCost ?? null;
  }

  get total(): number {
    return this.subtotalAfterDiscount + this.ivaAmount + (this.shippingCost ?? 0);
  }

  get canPlaceOrder(): boolean {
    return this.cartItems.length > 0
      && !!this.selectedDeliveryTypeName
      && !!this.address.street.trim()
      && !!this.address.doorNumber.trim()
      && !this.isPlacingOrder;
  }

  clearCart(): void {
    this._cartService.clear();
  }

  increaseItem(productCode: string): void {
    this._cartService.increase(productCode);
  }

  decreaseItem(productCode: string): void {
    this._cartService.decrease(productCode);
  }

  removeItem(productCode: string): void {
    this._cartService.remove(productCode);
  }

  placeOrder(): void {
    if (!this.canPlaceOrder) return;
    this.isPlacingOrder = true;
    this._ordersService.createOrder({
      deliveryType: this.selectedDeliveryTypeName!,
      address: {
        street: this.address.street,
        doorNumber: this.address.doorNumber,
        apartment: this.address.apartment || undefined,
      },
      items: this.cartItems.map(i => ({
        productCode: i.product.code,
        quantity: i.quantity,
      })),
    }).subscribe({
      next: () => {
        this._cartService.clear();
        this._toastService.success('Order placed successfully');
        this._router.navigate(['/my-orders']);
      },
      error: (err: Error) => {
        this._toastService.error(`Could not place order: ${getApiErrorMessage(err)}`);
        this.isPlacingOrder = false;
      },
    });
  }
}
