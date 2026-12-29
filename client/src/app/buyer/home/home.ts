import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EventDto } from '../../core/interfaces/event-dto';
import { EventService } from '../../core/services/event-service';
import { EventCard } from '../event-card/event-card';

@Component({
  selector: 'app-home',
  imports: [RouterLink, EventCard],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {
  private eventService = inject(EventService);

  events = signal<EventDto[]>([]);
  loading = signal(true);
  error = signal('');

  upcomingEvents = computed(() => this.events().slice(0, 3));

  ngOnInit(): void {
    this.eventService.getAll().subscribe({
      next: (data) => {
        this.events.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('לא הצלחנו לטעון את ההצגות. נסי שוב מאוחר יותר.');
        this.loading.set(false);
      },
    });
  }
}