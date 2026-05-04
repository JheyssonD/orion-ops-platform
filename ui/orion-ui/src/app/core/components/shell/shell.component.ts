import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './shell.component.html',
  styleUrl: './shell.component.css'
})
export class ShellComponent {
  public menuItems = [
    { path: '/oee-dashboard', label: 'OEE Dashboard', icon: '📊' },
    { path: '/orders', label: 'Gestión de Órdenes', icon: '📝' },
    { path: '/orders-dashboard', label: 'Dashboard Órdenes', icon: '📈' },
    { path: '/hourly-production', label: 'Producción x Hora', icon: '🕒' },
    { path: '/gap-dashboard', label: 'Análisis de Gaps', icon: '📉' }
  ];
}
