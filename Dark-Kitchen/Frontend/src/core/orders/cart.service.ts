import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { ProductResponse } from '../products/models/product-response.model';
import { SessionService } from '../session/session.service';

export interface CartItem {
  product: ProductResponse;
  quantity: number;
}

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly _userCart$ = new BehaviorSubject<Map<string, CartItem>>(new Map());

  readonly userCart$ = this._userCart$.asObservable();

  constructor(private readonly _sessionService: SessionService) {
    this._userCart$.next(this._loadFromStorage());
  }

  private _storageKey(): string | null {
    const userId = this._sessionService.currentUserId;
    return userId ? `dk_cart_${userId}` : null;
  }

  private _loadFromStorage(): Map<string, CartItem> {
    try {
      const key = this._storageKey();
      if (!key) return new Map();
      const raw = this._sessionService.getStoredItem(key);
      if (!raw) return new Map();
      const entries: [string, CartItem][] = JSON.parse(raw);
      return new Map(entries);
    } catch {
      return new Map();
    }
  }

  private _persist(items: Map<string, CartItem>): void {
    const key = this._storageKey();
    if (!key) return;
    this._sessionService.setStoredItem(key, JSON.stringify(Array.from(items.entries())));
  }

  private _emit(items: Map<string, CartItem>): void {
    this._userCart$.next(items);
    this._persist(items);
  }

  add(product: ProductResponse): void {
    const items = new Map(this._userCart$.value);
    const existing = items.get(product.code);
    items.set(product.code, { product, quantity: (existing?.quantity ?? 0) + 1 });
    this._emit(items);
  }

  increase(productCode: string): void {
    const items = new Map(this._userCart$.value);
    const item = items.get(productCode);
    if (!item) return;
    items.set(productCode, { ...item, quantity: item.quantity + 1 });
    this._emit(items);
  }

  decrease(productCode: string): void {
    const items = new Map(this._userCart$.value);
    const item = items.get(productCode);
    if (!item) return;
    if (item.quantity === 1) {
      items.delete(productCode);
    } else {
      items.set(productCode, { ...item, quantity: item.quantity - 1 });
    }
    this._emit(items);
  }

  remove(productCode: string): void {
    const items = new Map(this._userCart$.value);
    items.delete(productCode);
    this._emit(items);
  }

  clear(): void {
    this._emit(new Map());
  }

  getQuantity(productCode: string): number {
    return this._userCart$.value.get(productCode)?.quantity ?? 0;
  }

  getItemCount(): number {
    let count = 0;
    this._userCart$.value.forEach(item => (count += item.quantity));
    return count;
  }

  getSubtotal(): number {
    let total = 0;
    this._userCart$.value.forEach(item => (total += item.product.price * item.quantity));
    return total;
  }

  reload(): void {
    this._userCart$.next(this._loadFromStorage());
  }
}
