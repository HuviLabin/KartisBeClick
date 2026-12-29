export interface EventDto {
  id: number;
  title: string;
  description: string | null;
  startDateTime: string;
  basePrice: number;
  imageUrl: string | null;
  isActive: boolean;
  minPrice: number;
  availableSeats: number;
  availableAccessibleSeats: number;
}