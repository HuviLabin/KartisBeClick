import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { EventDto } from '../../core/interfaces/event-dto';
import { EventService } from '../../core/services/event-service';
import { EventCard } from '../event-card/event-card';

@Component({
  selector: 'app-show-list',
  imports: [FormsModule, EventCard],
  templateUrl: './show-list.html',
  styleUrl: './show-list.css',
})
export class ShowList implements OnInit {
  private eventService = inject(EventService);

  events = signal<EventDto[]>([]);
  loading = signal(true);
  error = signal('');

  searchText = signal('');
  fromDate = signal('');
  toDate = signal('');
  onlyAvailable = signal(false);

  filteredEvents = computed(() => {
    const text = this.searchText().trim();
    const from = this.fromDate();
    const to = this.toDate();
    const onlyAvailable = this.onlyAvailable();

    return this.events().filter((event) => {
      const eventDate = event.startDateTime.slice(0, 10);

      const matchesText = event.title.includes(text);
      const matchesFrom = !from || eventDate >= from;
      const matchesTo = !to || eventDate <= to;
      const matchesSeats = !onlyAvailable || event.availableSeats > 0;

      return matchesText && matchesFrom && matchesTo && matchesSeats;
    });
  });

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

  clearFilters(): void {
    this.searchText.set('');
    this.fromDate.set('');
    this.toDate.set('');
    this.onlyAvailable.set(false);
  }
}