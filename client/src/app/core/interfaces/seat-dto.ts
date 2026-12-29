export interface SeatDto {
  id: number;
  rowNumber: number;
  seatNumber: number;
  zoneId: number;
  zoneName: string;
  color: string;
  price: number;
  isAccessible: boolean;
  isAvailable: boolean;
}