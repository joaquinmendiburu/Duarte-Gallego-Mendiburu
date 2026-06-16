import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { SessionService } from '../../../core/session/session.service';

interface MenuItem {
  label: string;
  link?: string;
  roles?: string[];
  subItems?: MenuItem[];
  expanded?: boolean;
}

export const MENU: MenuItem[] = [
  { label: 'Home', link: '/home' },
  { label: 'Products', roles: ['Admin', 'Client'], subItems: [
    { label: 'View products', link: '/products', roles: ['Admin', 'Client'] },
    { label: 'Management', link: '/products/manage', roles: ['Admin'] },
    { label: 'Import products', link: '/products/import', roles: ['Admin'] },
  ] },
  {
    label: 'Promotions', roles: ['Admin', 'Client'], subItems: [
    { label: 'View promotions', link: '/promotions', roles: ['Admin', 'Client'] },
    { label: 'Management', link: '/promotions/manage', roles: ['Admin'] },
  ] },
  {
    label: 'Orders', roles: ['Admin', 'Dispatcher'], subItems: [  
    { label: 'View orders', link: '/orders', roles: ['Admin', 'Dispatcher'] },
  ] },
  {
    label: 'Delivery types', link: '/delivery-types', roles: ['Admin'] },
  { label: 'My cart', link: '/my-cart', roles: ['Client'] },
  {
    label: 'My orders', link: '/my-orders', roles: ['Client'] },
  {
    label: 'Users', link: '/users', roles: ['Admin'] },
  {
    label: 'Reports', roles: ['Admin'], subItems: [
    { label: 'Top 5 products', link: '/reports/top-products', roles: ['Admin'] },
    { label: 'Total sales', link: '/reports/sales', roles: ['Admin'] },
  ] },
  { label: 'Audit logs', link: '/audit-logs', roles: ['Admin'] },
];


@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './sidebar.component.html',
})
export class SidebarComponent implements OnInit {
  menuItems: MenuItem[] = [];

  constructor(private readonly _session: SessionService) {}

  ngOnInit(): void {
    const role = this._session.currentRole ?? '';
    this.menuItems = this.filterByRole(MENU, role);
  }

  toggle(item: MenuItem): void {
    item.expanded = !item.expanded;
  }

  hasSubItems(item: MenuItem): boolean {
    return !!item.subItems?.length;
  }

  private filterByRole(items: MenuItem[], role: string): MenuItem[] {
    return items
      .map(item => {
        const subItems = item.subItems
          ? this.filterByRole(item.subItems, role)
          : undefined;
        const clone: MenuItem = { ...item, subItems };
        const visibleByRole =
          !clone.roles || clone.roles.length === 0 || clone.roles.includes(role);
        const hasVisibleChildren = !!clone.subItems && clone.subItems.length > 0;
        return visibleByRole || hasVisibleChildren ? clone : null;
      })
      .filter((x): x is MenuItem => x !== null);
  }
}
