export interface OrderSeatDto {
  seatId: number;
  rowNumber: number;
  seatNumber: number;
  zoneName: string;
  isAccessible: boolean;
  price: number;
}

export interface OrderDto {
  id: number;
  orderNumber: string;
  eventId: number;
  eventTitle: string;
  eventStartDateTime: string;
  fullName: string;
  email: string;
  phone: string;
  needsAccessibility: boolean;
  termsAccepted: boolean;
  totalPrice: number;
  createdAt: string;
  seats: OrderSeatDto[];
  canEdit: boolean;
  canCancel: boolean;
}

export interface CreateOrderDto {
  eventId: number;
  fullName: string;
  email: string;
  phone: string;
  needsAccessibility: boolean;
  termsAccepted: boolean;
  seatIds: number[];
}

export interface UpdateOrderDto {
  email: string;
  fullName: string;
  phone: string;
  needsAccessibility: boolean;
}

export interface RemoveSeatResultDto {
  orderDeleted: boolean;
  order: OrderDto | null;
}