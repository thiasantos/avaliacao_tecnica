import { Component, OnInit } from '@angular/core';
import { OrderService } from '../../../../core/services/order';
import { OrderDetail } from '../../../../shared/models/order.model';


@Component({
  selector: 'app-order-list',
  templateUrl: 'order-list.html',
  styleUrls: ['order-list.css'],
  standalone: false
})
export class OrderListComponent implements OnInit {
  orders: OrderDetail[] = [];
  loading = false;
  errorMessage = '';

  constructor(private orderService: OrderService) { }

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.loading = true;
    this.orderService.getAll().subscribe({
      next: (data) => {
        this.orders = data;
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Erro ao carregar pedidos. Verifique se o Backend está rodando.';
        this.loading = false;
        console.error(err);
      }
    });
  }

  deleteOrder(id: string): void {
    if (confirm('Deseja realmente remover este pedido?')) {
      this.orderService.delete(id).subscribe(() => {
        // Atualiza a lista local removendo o item deletado
        this.orders = this.orders.filter(o => o.id !== id);
      });
    }
  }
}