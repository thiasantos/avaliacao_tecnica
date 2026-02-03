import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { OrderService } from '../../../../core/services/order';

@Component({
  selector: 'app-order-form',
  templateUrl: './order-form.html'
})
export class OrderFormComponent implements OnInit {
  orderForm: FormGroup;
  isEditMode = false;
  orderId: string | null = null;
  // Mock de produtos (em um cenário real, viria de um ProductService)
  availableProducts = [
    { id: 'E6FCFA66-1591-4720-B9A9-0B7935178998', name: 'Produto Premium' },
    { id: '1F6EC529-21D7-4B4A-BC9D-D096A9465A78', name: 'Produto Standard' },
    { id: '0927AE06-8E2A-4737-8CE4-F5CFD83D4523', name: 'Produto Econômico' }
  ];

  constructor(
    private fb: FormBuilder,
    private orderService: OrderService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.orderForm = this.fb.group({
      status: [1, Validators.required], // 1 = Novo
      items: this.fb.array([], Validators.required)
    });
  }

  ngOnInit(): void {
    this.orderId = this.route.snapshot.paramMap.get('id');
    if (this.orderId) {
      this.isEditMode = true;
      this.loadOrder();
    }
  }

  get items(): FormArray {
    return this.orderForm.get('items') as FormArray;
  }

  addItem(): void {
    this.items.push(this.fb.group({
      productId: ['', Validators.required],
      quantity: [1, [Validators.required, Validators.min(1)]]
    }));
  }

  removeItem(index: number): void {
    this.items.removeAt(index);
  }

  onSubmit(): void {
    if (this.orderForm.invalid) return;

    // Lógica de Especialista: Agrupar produtos duplicados antes de enviar
    const rawItems = this.orderForm.value.items;
    const groupedItems: any[] = [];

    rawItems.forEach((item: any) => {
      const existing = groupedItems.find(x => x.productId === item.productId);
      if (existing) {
        existing.quantity += item.quantity;
      } else {
        groupedItems.push({ ...item });
      }
    });

    const payload = { ...this.orderForm.value, items: groupedItems };

    if (this.isEditMode) {
      this.orderService.update(this.orderId!, payload).subscribe(() => this.router.navigate(['/orders']));
    } else {
      this.orderService.create(payload).subscribe(() => this.router.navigate(['/orders']));
    }
  }

  private loadOrder(): void {
    this.orderService.getById(this.orderId!).subscribe(order => {
      this.orderForm.patchValue({ status: order.status });
      // Preencher o FormArray com os itens existentes
    });
  }
}