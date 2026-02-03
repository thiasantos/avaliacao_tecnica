import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms'; // Added this

import { OrdersRoutingModule } from './modules/orders/orders-routing-module';
import { OrderListComponent } from './modules/orders/pages/order-list/order-list';
import { OrderFormComponent } from './modules/orders/pages/order-form/order-form'; // Import correctly
import { OrderDetail } from './modules/orders/pages/order-detail/order-detail'; // Import correctly

@NgModule({
  declarations: [
    OrderListComponent,
    OrderFormComponent, // Added to declarations
    OrderDetail         // Added to declarations
  ],
  imports: [
    CommonModule,
    OrdersRoutingModule,
    ReactiveFormsModule // Added to imports
  ]
})
export class OrdersModule { }