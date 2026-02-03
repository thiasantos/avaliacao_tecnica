import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';

import { OrdersRoutingModule } from './orders-routing-module';
import { OrderListComponent } from './pages/order-list/order-list';
import { OrderFormComponent } from './pages/order-form/order-form';
import { OrderDetail } from './pages/order-detail/order-detail';


@NgModule({
  declarations: [
    OrderListComponent,
    OrderFormComponent,
    OrderDetail
  ],
  imports: [
    CommonModule,
    OrdersRoutingModule,
    ReactiveFormsModule
  ]
})
export class OrdersModule { }
