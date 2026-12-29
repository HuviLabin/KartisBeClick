import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../api-url';
import { EventDto } from '../interfaces/event-dto';
import { SeatDto } from '../interfaces/seat-dto';

@Injectable({
  providedIn: 'root',
})
export class EventService {
  private http = inject(HttpClient);
  private url = `${API_URL}/events`;

  getAll(): Observable<EventDto[]> {
    return this.http.get<EventDto[]>(this.url);
  }

  getById(id: number): Observable<EventDto> {
    return this.http.get<EventDto>(`${this.url}/${id}`);
  }

  getSeats(eventId: number): Observable<SeatDto[]> {
    return this.http.get<SeatDto[]>(`${this.url}/${eventId}/seats`);
  }
}