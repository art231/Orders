export enum OrderStatus {
  Created = 1,
  Shipped = 2,
  Delivered = 3,
  Cancelled = 4,
}

export interface Order {
  id: string;
  orderNumber: string;
  description: string;
  status: OrderStatus;
  createdAt: string;
  updatedAt: string;
}

export interface CreateOrderDto {
  orderNumber: string;
  description: string;
}

export interface UpdateOrderStatusDto {
  status: OrderStatus;
}

export interface OrdersResponse {
  orders: Order[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

export function getStatusText(status: OrderStatus): string {
  switch (status) {
    case OrderStatus.Created:
      return 'Создан';
    case OrderStatus.Shipped:
      return 'Отправлен';
    case OrderStatus.Delivered:
      return 'Доставлен';
    case OrderStatus.Cancelled:
      return 'Отменен';
    default:
      return 'Неизвестно';
  }
}

export function getStatusColor(status: OrderStatus): string {
  switch (status) {
    case OrderStatus.Created:
      return 'primary';
    case OrderStatus.Shipped:
      return 'warning';
    case OrderStatus.Delivered:
      return 'success';
    case OrderStatus.Cancelled:
      return 'error';
    default:
      return 'default';
  }
}
