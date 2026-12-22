export interface CafeTable {
  cafeTableId: number;
  tableNumber: number;
  seatCapacity: number;
  isActive: boolean;
}

export interface TableUpsertDto {
  tableNumber: number;
  seatCapacity: number;
  isActive: boolean;
}

export interface OpenOrderSummary {
  cafeOrderId: number;
  cafeTableId: number | null;
}