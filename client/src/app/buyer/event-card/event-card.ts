import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EventDto } from '../../core/interfaces/event-dto';

@Component({
  selector: 'app-event-card',
  imports: [DatePipe, DecimalPipe, RouterLink],
  templateUrl: './event-card.html',
  styleUrl: './event-card.css',
})
export class EventCard {
  event = input.required<EventDto>();
}