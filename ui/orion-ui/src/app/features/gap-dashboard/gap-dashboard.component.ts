import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-gap-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="p-8">
      <h1 class="text-3xl font-black text-white uppercase tracking-widest mb-4 text-orion-danger">Análisis de Gaps</h1>
      <div class="bg-slate-800 border border-slate-700 p-12 rounded-2xl text-center">
        <p class="text-slate-400 font-medium">Módulo de Productividad y Desvíos en construcción...</p>
      </div>
    </div>
  `
})
export class GapDashboardComponent {}
