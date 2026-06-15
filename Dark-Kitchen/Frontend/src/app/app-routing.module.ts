import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { authGuard } from '../guards/auth.guard';
import { noAuthGuard } from '../guards/no-auth.guard';
import { roleGuard } from '../guards/role.guard';
import { BaseComponent } from './components/base/base.component';
import { LoginComponent } from './pages/login/login.component';

const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent, canActivate: [noAuthGuard] },
  { path: 'register', loadComponent: () => import('./pages/register/register.component').then(c => c.RegisterComponent), canActivate: [noAuthGuard] },
  {
    path: '',
    component: BaseComponent,
    canActivate: [authGuard],
    children: [
      { path: 'home', loadComponent: () => import('./pages/home/home.component').then(c => c.HomeComponent) },
      { path: 'users', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/users/users.component').then(c => c.UsersComponent) },
      { path: 'users/add', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/users/add-user/add-user.component').then(c => c.AddUserComponent) },
      { path: 'users/edit/:id', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/users/edit-user/edit-user.component').then(c => c.EditUserComponent) },
      { path: 'orders', canActivate: [roleGuard(['Admin', 'Dispatcher'])], loadComponent: () => import('./pages/orders/orders.component').then(c => c.OrdersComponent) },
      { path: 'orders/detail/:id', canActivate: [roleGuard(['Admin', 'Dispatcher'])], loadComponent: () => import('./pages/orders/order-detail/order-detail.component').then(c => c.OrderDetailComponent) },
      { path: 'delivery-types', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/delivery-types/delivery-types.component').then(c => c.DeliveryTypesComponent) },
      { path: 'delivery-types/add', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/delivery-types/add-delivery-type/add-delivery-type.component').then(c => c.AddDeliveryTypeComponent) },
      { path: 'delivery-types/edit/:id', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/delivery-types/edit-delivery-type/edit-delivery-type.component').then(c => c.EditDeliveryTypeComponent) },
      { path: 'my-orders', canActivate: [roleGuard(['Client'])], loadComponent: () => import('./pages/my-orders/my-orders.component').then(c => c.MyOrdersComponent) },
      { path: 'cart', canActivate: [roleGuard(['Client'])], loadComponent: () => import('./pages/cart/cart.component').then(c => c.CartComponent) },
      { path: 'promotions', canActivate: [roleGuard(['Admin', 'Client'])], loadComponent: () => import('./pages/promotions/promotions.component').then(c => c.PromotionsComponent) },
      { path: 'promotions/manage', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/promotions/manage-promotions.component').then(c => c.ManagePromotionsComponent) },
      { path: 'promotions/manage/add', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/promotions/add-promotion/add-promotion.component').then(c => c.AddPromotionComponent) },
      { path: 'promotions/manage/edit/:id', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/promotions/edit-promotion/edit-promotion.component').then(c => c.EditPromotionComponent) },
      { path: 'reports/top-products', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/reports/top-products-report.component').then(c => c.TopProductsReportComponent) },
      { path: 'reports/sales', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/reports/sales-report.component').then(c => c.SalesReportComponent) },
      { path: 'products', canActivate: [roleGuard(['Admin', 'Client'])], loadComponent: () => import('./pages/products/products.component').then(c => c.ProductsComponent) },
      { path: 'products/manage', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/products/manage-products.component').then(c => c.ManageProductsComponent) },
      { path: 'products/manage/add', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/products/add-product/add-product.component').then(c => c.AddProductComponent)},
      { path: 'products/manage/edit/:id', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/products/edit-product/edit-product.component').then(c => c.EditProductComponent)},
      { path: 'products/import', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/products/import-products.component').then(c => c.ImportProductsComponent) },
      { path: 'audit-logs', canActivate: [roleGuard(['Admin'])], loadComponent: () => import('./pages/audit-logs/audit-logs.component').then(c => c.AuditLogsComponent) },
    ],
  },
  { path: '**', redirectTo: 'login', pathMatch: 'full' },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule],
})
export class AppRoutingModule {}
