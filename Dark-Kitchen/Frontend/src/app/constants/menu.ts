import { MenuItem } from '../models/menu-item';

export const MENU: MenuItem[] = [
  {
    label: 'Home',
    link: '/home',
  },
  {
    label: 'Products',
    roles: ['Admin', 'Client'],
    subItems: [
      { label: 'View products', link: '/products', roles: ['Admin', 'Client'] },
      { label: 'Management', link: '/products/manage', roles: ['Admin'] },
      { label: 'Import products', link: '/products/import', roles: ['Admin'] },
    ],
  },
  {
    label: 'Promotions',
    roles: ['Admin', 'Client'],
    subItems: [
      { label: 'View promotions', link: '/promotions', roles: ['Admin', 'Client'] },
      { label: 'Management', link: '/promotions/manage', roles: ['Admin'] },
    ],
  },
  {
    label: 'Orders',
    roles: ['Admin', 'Dispatcher'],
    subItems: [
      { label: 'View orders', link: '/orders', roles: ['Admin', 'Dispatcher'] },
    ],
  },
  {
    label: 'My orders',
    link: '/my-orders',
    roles: ['Client'],
  },
  {
    label: 'Users',
    link: '/users',
    roles: ['Admin'],
  },
  {
    label: 'Delivery types',
    link: '/delivery-types',
    roles: ['Admin'],
  },
  {
    label: 'Reports',
    roles: ['Admin'],
    subItems: [
      { label: 'Top 5 products', link: '/reports/top-products', roles: ['Admin'] },
      { label: 'Total sales', link: '/reports/sales', roles: ['Admin'] },
    ],
  },
  {
    label: 'Audit logs',
    link: '/audit-logs',
    roles: ['Admin'],
  },
];
