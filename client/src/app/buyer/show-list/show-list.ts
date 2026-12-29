import { Component, inject, OnInit, signal } from '@angular/core';
import { EventDto } from '../../core/interfaces/event-dto';
import { EventService } from '../../core/services/event-service';

@Component({
  selector: 'app-show-list',
  imports: [],
  templateUrl: './show-list.html',
  styleUrl: './show-list.css',
})
export class ShowList implements OnInit {
  private eventService = inject(EventService);

  events = signal<EventDto[]>([]);
  loading = signal(true);
  error = signal('');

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