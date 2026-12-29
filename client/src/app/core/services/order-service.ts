import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../api-url';
import {
  CreateOrderDto,
  OrderDto,
  RemoveSeatResultDto,
  UpdateOrderDto,
} from '../interfaces/order-dto';

@Injectable({
  providedIn: 'root',
})
export class OrderService {
  private http = inject(HttpClient);
  private url = `${API_URL}/orders`;

  create(order: CreateOrderDto): Observable<OrderDto> {
    return this.http.post<OrderDto>(this.url, order);
  }

  find(orderNumber: string, email: string): Observable<OrderDto> {
    return this.http.post<OrderDto>(`${this.url}/find`, { orderNumber, email });
  }

  update(orderNumber: string, order: UpdateOrderDto): Observable<OrderDto> {
    return this.http.put<OrderDto>(`${this.url}/${orderNumber}`, order);
  }

  removeSeat(orderNumber: string, seatId: number, email: string): Observable<RemoveSeatResultDto> {
    return this.http.delete<RemoveSeatResultDto>(`${this.url}/${orderNumber}/seats/${seatId}`, {
      headers: { 'X-Order-Email': email },
    });
  }

  cancel(orderNumber: string, email: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${orderNumber}`, {
      headers: { 'X-Order-Email': email },
    });
  }
}