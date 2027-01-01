import { Injectable, signal } from '@angular/core';
import { EventDto } from '../interfaces/event-dto';
import { SeatDto } from '../interfaces/seat-dto';

@Injectable({
  providedIn: 'root',
})
export class BookingService {
  event = signal<EventDto | null>(null);
  seats = signal<SeatDto[]>([]);
  needsAccessibility = signal(false);
  message = signal('');

  save(event: EventDto, seats: SeatDto[], needsAccessibility: boolean): void {
    this.event.set(event);
    this.seats.set(seats);
    this.needsAccessibility.set(needsAccessibility);
  }

  clear(): void {
    this.event.set(null);
    this.seats.set([]);
    this.needsAccessibility.set(false);
  }
}