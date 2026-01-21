import axios from 'axios';
import { Order, OrderStatus, OrdersResponse, CreateOrderDto } from '../types/order';

const API_BASE_URL = process.env.REACT_APP_API_URL || 'http://localhost:5000';

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export const ordersApi = {
  // Получить список заказов с пагинацией
  getOrders: async (pageNumber: number = 1, pageSize: number = 10): Promise<OrdersResponse> => {
    const response = await apiClient.get('/api/orders', {
      params: { pageNumber, pageSize },
    });
    return response.data;
  },

  // Получить заказ по ID
  getOrderById: async (id: string): Promise<Order> => {
    const response = await apiClient.get(`/api/orders/${id}`);
    return response.data;
  },

  // Создать новый заказ
  createOrder: async (orderData: CreateOrderDto): Promise<Order> => {
    const response = await apiClient.post('/api/orders', orderData);
    return response.data;
  },

  // Обновить статус заказа
  updateOrderStatus: async (id: string, status: OrderStatus): Promise<Order> => {
    const response = await apiClient.patch(`/api/orders/${id}/status`, { status });
    return response.data;
  },

  // Удалить заказ
  deleteOrder: async (id: string): Promise<void> => {
    await apiClient.delete(`/api/orders/${id}`);
  },

  // Подписаться на события заказа (SSE)
  subscribeToOrderEvents: (orderId: string, onMessage: (event: MessageEvent) => void) => {
    const eventSource = new EventSource(`${API_BASE_URL}/api/orderevents/${orderId}`);

    eventSource.onmessage = onMessage;
    eventSource.addEventListener('order-updated', onMessage);
    eventSource.addEventListener('error', (event) => {
      console.error('SSE Error:', event);
    });

    return () => {
      eventSource.close();
    };
  },
};

export default apiClient;
