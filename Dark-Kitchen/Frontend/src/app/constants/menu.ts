import { MenuItem } from '../models/menu-item';

export const MENU: MenuItem[] = [
  {
    label: 'Home',
    link: '/home',
  },
  {
    label: 'Products',
    icon: 'box',
    roles: ['Admin', 'Client'],
    subItems: [
      { label: 'View products', link: '/products', roles: ['Admin', 'Client'] },
      { label: 'Management', link: '/products/manage', roles: ['Admin'] },
    ],
  },
  {
    label: 'Promotions',
    icon: 'tag',
    roles: ['Admin', 'Client'],
    subItems: [
      { label: 'View promotions', link: '/promotions', roles: ['Admin', 'Client'] },
      { label: 'Management', link: '/promotions/manage', roles: ['Admin'] },
    ],
  },
  {
    label: 'Orders',
    icon: 'shopping-cart',
    roles: ['Admin', 'Dispatcher'],
    subItems: [
      { label: 'View orders', link: '/orders', roles: ['Admin', 'Dispatcher'] },
    ],
  },
  {
    label: 'My orders',
    link: '/my-orders',
    icon: 'list',
    roles: ['Client'],
  },
  {
    label: 'Users',
    link: '/users',
    icon: 'users',
    roles: ['Admin'],
  },
  {
    label: 'Delivery types',
    link: '/delivery-types',
    icon: 'truck',
    roles: ['Admin'],
  },
  {
    label: 'Reports',
    icon: 'bar-chart-2',
    roles: ['Admin'],
    subItems: [
      { label: 'Top 5 products', link: '/reports/top-products', roles: ['Admin'] },
      { label: 'Total sales', link: '/reports/sales', roles: ['Admin'] },
    ],
  },
  {
    label: 'Audit logs',
    link: '/audit-logs',
    icon: 'file-text',
    roles: ['Admin'],
  },
];
