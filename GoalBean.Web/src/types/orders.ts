export interface OrderItem {
  orderItemId: number;
  productId: number;
  productName: string;
  quantity: number;
  unitPriceUSD: number;
  lineTotalUSD: number;
}

export interface CafeOrder {
  cafeOrderId: number;
  cafeTableId: number | null;
  tableNumber: number | null;
  status: string;
  createdAt: string;
  exchangeRate: number;
  totalUSD: number;
  totalLBP: number;
  orderItems: OrderItem[];
}