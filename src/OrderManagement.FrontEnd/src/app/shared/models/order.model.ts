export interface OrderItem {
  productId: string;
  productName: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
}

export interface Customer {
  name: string;
  email: string;
  phone: string;
}

export interface OrderDetail {
  id: string;
  orderDate: Date;
  totalAmount: number;
  status: string;
  customer: Customer;
  items: OrderItem[];
}