export interface Category {
  categoryId: number;
  name: string;
}

export interface CategoryUpsertDto {
  name: string;
}