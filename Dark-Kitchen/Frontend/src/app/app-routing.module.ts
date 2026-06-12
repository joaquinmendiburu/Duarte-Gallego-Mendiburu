import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { authGuard } from '../guards/auth.guard';
import { noAuthGuard } from '../guards/no-auth.guard';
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
      { path: 'users', loadComponent: () => import('./pages/users/users.component').then(c => c.UsersComponent) },
      { path: 'users/add', loadComponent: () => import('./pages/users/add-user/add-user.component').then(c => c.AddUserComponent) },
      { path: 'users/edit/:id', loadComponent: () => import('./pages/users/edit-user/edit-user.component').then(c => c.EditUserComponent) },
      { path: 'orders', loadComponent: () => import('./pages/orders/orders.component').then(c => c.OrdersComponent) },
      { path: 'orders/detail/:id', loadComponent: () => import('./pages/orders/order-detail/order-detail.component').then(c => c.OrderDetailComponent) },
      { path: 'my-orders', loadComponent: () => import('./pages/my-orders/my-orders.component').then(c => c.MyOrdersComponent) },
      { path: 'promotions', loadComponent: () => import('./pages/promotions/promotions.component').then(c => c.PromotionsComponent) },
      { path: 'promotions/manage', loadComponent: () => import('./pages/promotions/manage-promotions.component').then(c => c.ManagePromotionsComponent) },
      { path: 'promotions/manage/add', loadComponent: () => import('./pages/promotions/add-promotion/add-promotion.component').then(c => c.AddPromotionComponent) },
      { path: 'promotions/manage/edit/:id', loadComponent: () => import('./pages/promotions/edit-promotion/edit-promotion.component').then(c => c.EditPromotionComponent) },
      { path: 'reports/top-products', loadComponent: () => import('./pages/reports/top-products-report.component').then(c => c.TopProductsReportComponent) },
      { path: 'reports/sales', loadComponent: () => import('./pages/reports/sales-report.component').then(c => c.SalesReportComponent) },
      { path: 'audit-logs', loadComponent: () => import('./pages/audit-logs/audit-logs.component').then(c => c.AuditLogsComponent) },
    ],
  },
  { path: '**', redirectTo: 'login', pathMatch: 'full' },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule],
})
export class AppRoutingModule {}
