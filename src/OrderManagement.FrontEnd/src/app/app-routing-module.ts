import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { OrderListComponent } from './modules/orders/pages/order-list/order-list';
import { provideHttpClient } from '@angular/common/http';

const routes: Routes = [
  { 
    path: 'orders', 
    loadChildren: () => import('./modules/orders/orders-routing-module').then(m => m.OrdersRoutingModule) 
  },
  { path: '', redirectTo: 'orders', pathMatch: 'full' } // Redireciona a raiz para a lista
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule],
  providers: [
    //provideBrowserGlobalErrorListeners(),
    provideHttpClient()
  ]
})
export class AppRoutingModule { }
