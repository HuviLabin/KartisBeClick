import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./buyer/home/home').then(m => m.Home)
  },
  {
    path: 'events',
    loadComponent: () => import('./buyer/show-list/show-list').then(m => m.ShowList)
  },
  {
  path: 'events/:id',
  loadComponent: () => import('./buyer/seat-map/seat-map').then(m => m.SeatMap)
},
  {
    path: 'orders/find',
    loadComponent: () => import('./buyer/find-order/find-order').then(m => m.FindOrder)
  },
  {
    path: '**',
    loadComponent: () => import('./shared/not-found/not-found').then(m => m.NotFound)
  }
];