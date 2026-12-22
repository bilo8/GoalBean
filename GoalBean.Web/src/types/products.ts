export interface Product {
  productId: number;
  name: string;
  priceUSD: number;
  categoryId: number;
  isAvailable: boolean;
}

export type { Category } from "./categories";

export interface ProductUpsertDto {
  name: string;
  priceUSD: number;
  categoryId: number;
  isAvailable: boolean;
}