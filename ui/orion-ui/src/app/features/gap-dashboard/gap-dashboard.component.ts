import { Component, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-gap-dashboard',
  standalone: true,
  imports: [CommonModule],
  changeDetection: ChangeDetectionStrategy.Eager,
  template: `
    <div class="page-container-standard">
      <header class="page-header-premium amber">
        <div class="glass-accent bg-orion-amber/10"></div>
        <div class="header-title-group">
          <h1>Análisis de <span class="text-orion-amber">Gaps</span></h1>
          <p>Módulo de Productividad y Desvíos Operacionales</p>
        </div>
      </header>

      <div class="bento-card-static text-center p-20">
        <div class="text-6xl mb-6 opacity-40">🚧</div>
        <h3 class="text-xl font-black uppercase text-slate-400">Módulo en Construcción</h3>
        <p class="text-slate-500 mt-2 font-medium">
          Estamos calibrando los motores de analítica predictiva.
        </p>
      </div>
    </div>
  `,
})
export class GapDashboardComponent {}
