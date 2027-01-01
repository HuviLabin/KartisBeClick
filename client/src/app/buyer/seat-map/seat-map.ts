import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin } from 'rxjs';
import { EventDto } from '../../core/interfaces/event-dto';
import { SeatDto } from '../../core/interfaces/seat-dto';
import { BookingService } from '../../core/services/booking-service';
import { EventService } from '../../core/services/event-service';

@Component({
  selector: 'app-seat-map',
  imports: [DatePipe, DecimalPipe],
  templateUrl: './seat-map.html',
  styleUrl: './seat-map.css',
})
export class SeatMap implements OnInit {
  // חלק 1: כלים
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private eventService = inject(EventService);
  private bookingService = inject(BookingService);

  // חלק 2: מידע בסיסי
  event = signal<EventDto | null>(null);
  seats = signal<SeatDto[]>([]);
  loading = signal(true);
  error = signal('');

  notice = signal('');

  selectedIds = signal<number[]>([]);
  needsAccessibility = signal(false);

  // חלק 3: מידע מחושב
  rows = computed(() => {
    const rowNumbers = [...new Set(this.seats().map((seat) => seat.rowNumber))];
    rowNumbers.sort((a, b) => a - b);

    return rowNumbers.map((rowNumber) => ({
      rowNumber,
      seats: this.seats()
        .filter((seat) => seat.rowNumber === rowNumber)
        .sort((a, b) => a.seatNumber - b.seatNumber),
    }));
  });

  zones = computed(() => {
    const zoneIds = [...new Set(this.seats().map((seat) => seat.zoneId))];
    return zoneIds.map((zoneId) => this.seats().find((seat) => seat.zoneId === zoneId)!);
  });

  selectedSeats = computed(() =>
    this.seats().filter((seat) => this.selectedIds().includes(seat.id)),
  );

  total = computed(() => this.selectedSeats().reduce((sum, seat) => sum + seat.price, 0));

  readOnlyMessage = computed(() => {
    const event = this.event();
    if (!event) return '';
    if (!event.isActive) return 'ההצגה אינה פתוחה להזמנות. המפה מוצגת לצפייה בלבד.';
    if (new Date(event.startDateTime) <= new Date()) {
      return 'ההצגה כבר התחילה. המפה מוצגת לצפייה בלבד.';
    }
    return '';
  });

  // חלק 4: טעינה מהשרת
  ngOnInit(): void {

    this.notice.set(this.bookingService.message());
    this.bookingService.message.set('');

    const id = Number(this.route.snapshot.paramMap.get('id'));

    forkJoin({
      event: this.eventService.getById(id),
      seats: this.eventService.getSeats(id),
    }).subscribe({
      next: (result) => {
        this.event.set(result.event);
        this.seats.set(result.seats);
        this.loading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.error.set(
          err.status === 404 ? 'ההצגה לא נמצאה.' : 'לא הצלחנו לטעון את המפה. נסי שוב מאוחר יותר.',
        );
        this.loading.set(false);
      },
    });
  }

  // חלק 5: בחירת מושבים
  isSelected(seat: SeatDto): boolean {
    return this.selectedIds().includes(seat.id);
  }

  canSelect(seat: SeatDto): boolean {
    if (this.readOnlyMessage()) return false;
    if (!seat.isAvailable) return false;
    if (seat.isAccessible && !this.needsAccessibility()) return false;
    return true;
  }

  toggleSeat(seat: SeatDto): void {
    if (!this.canSelect(seat)) return;

    if (this.isSelected(seat)) {
      this.selectedIds.update((ids) => ids.filter((id) => id !== seat.id));
    } else {
      this.selectedIds.update((ids) => [...ids, seat.id]);
    }
  }

  toggleAccessibility(): void {
    this.needsAccessibility.update((value) => !value);

    if (!this.needsAccessibility()) {
      const regularSeats = this.selectedSeats().filter((seat) => !seat.isAccessible);
      this.selectedIds.set(regularSeats.map((seat) => seat.id));
    }
  }

  // חלק 6: מעבר לטופס
  continueToOrder(): void {
    const event = this.event();
    if (!event || this.selectedSeats().length === 0) return;

    this.bookingService.save(event, this.selectedSeats(), this.needsAccessibility());
    this.router.navigate(['/events', event.id, 'order']);
  }
}