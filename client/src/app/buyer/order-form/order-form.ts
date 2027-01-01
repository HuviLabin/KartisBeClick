import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { CreateOrderDto } from '../../core/interfaces/order-dto';
import { BookingService } from '../../core/services/booking-service';
import { OrderService } from '../../core/services/order-service';

@Component({
  selector: 'app-order-form',
  imports: [ReactiveFormsModule, DatePipe, DecimalPipe],
  templateUrl: './order-form.html',
  styleUrl: './order-form.css',
})
export class OrderForm implements OnInit {
  private fb = inject(NonNullableFormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private bookingService = inject(BookingService);
  private orderService = inject(OrderService);

    event = this.bookingService.event;
  seats = this.bookingService.seats;
  total = computed(() => this.seats().reduce((sum, seat) => sum + seat.price, 0));

  submitting = signal(false);
  error = signal('');

    form = this.fb.group({
    fullName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(100)]],
    phone: ['', [Validators.required, Validators.pattern(/^0\d{8,9}$/)]],
    needsAccessibility: [false],
    termsAccepted: [false, [Validators.requiredTrue]],
  });

    ngOnInit(): void {
    const eventId = Number(this.route.snapshot.paramMap.get('id'));

    if (this.event()?.id !== eventId || this.seats().length === 0) {
      this.router.navigate(['/events', eventId]);
      return;
    }

    this.form.controls.needsAccessibility.setValue(this.bookingService.needsAccessibility());

    if (this.seats().some((seat) => seat.isAccessible)) {
      this.form.controls.needsAccessibility.addValidators(Validators.requiredTrue);
      this.form.controls.needsAccessibility.updateValueAndValidity();
    }
  }

    hasError(field: string, errorName: string): boolean {
    const control = this.form.get(field);
    return !!control && control.touched && control.hasError(errorName);
  }

    submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const event = this.event();
    if (!event) return;

    const order: CreateOrderDto = {
      ...this.form.getRawValue(),
      eventId: event.id,
      seatIds: this.seats().map((seat) => seat.id),
    };

    this.submitting.set(true);
    this.error.set('');

    this.orderService.create(order).subscribe({
      next: (created) => {
        this.bookingService.clear();
        this.router.navigate(['/orders', created.orderNumber, 'confirmation']);
      },
      error: (err: HttpErrorResponse) => this.handleError(err, event.id),
    });
  }

    private handleError(err: HttpErrorResponse, eventId: number): void {
    this.submitting.set(false);

    if (err.status === 409) {
      this.bookingService.clear();
      this.bookingService.message.set(
        'אחד המושבים שבחרת נתפס בינתיים. המפה עודכנה, ואפשר לבחור מושבים מחדש.',
      );
      this.router.navigate(['/events', eventId]);
      return;
    }

    this.error.set(err.error?.message ?? 'לא הצלחנו לשמור את ההזמנה. נסי שוב מאוחר יותר.');
  }
}