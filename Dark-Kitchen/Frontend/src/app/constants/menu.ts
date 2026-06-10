import { MenuItem } from '../models/menu-item';

export const MENU: MenuItem[] = [
  {
    label: 'Inicio',
    link: '/home',
  },
  {
    label: 'Productos',
    icon: 'box',
    roles: ['Admin', 'Client'],
    subItems: [
      { label: 'Ver productos', link: '/products', roles: ['Admin', 'Client'] },
      { label: 'Gestión', link: '/products/manage', roles: ['Admin'] },
    ],
  },
  {
    label: 'Promociones',
    icon: 'tag',
    roles: ['Admin', 'Client'],
    subItems: [
      { label: 'Ver promociones', link: '/promotions', roles: ['Admin', 'Client'] },
      { label: 'Gestión', link: '/promotions/manage', roles: ['Admin'] },
    ],
  },
  {
    label: 'Pedidos',
    icon: 'shopping-cart',
    roles: ['Admin', 'Dispatcher'],
    subItems: [
      { label: 'Ver pedidos', link: '/orders', roles: ['Admin', 'Dispatcher'] },
    ],
  },
  {
    label: 'Mis pedidos',
    link: '/my-orders',
    icon: 'list',
    roles: ['Client'],
  },
  {
    label: 'Usuarios',
    link: '/users',
    icon: 'users',
    roles: ['Admin'],
  },
  {
    label: 'Tipos de entrega',
    link: '/delivery-types',
    icon: 'truck',
    roles: ['Admin'],
  },
  {
    label: 'Reportes',
    link: '/reports',
    icon: 'bar-chart-2',
    roles: ['Admin'],
  },
];
