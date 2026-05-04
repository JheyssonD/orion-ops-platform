import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="p-8">
      <h1 class="text-3xl font-black text-white uppercase tracking-widest mb-4">Gestión de Órdenes</h1>
      <div class="bg-slate-800 border border-slate-700 p-12 rounded-2xl text-center">
        <p class="text-slate-400 font-medium">Módulo de Ejecución de Órdenes en construcción...</p>
        <div class="mt-6 flex justify-center gap-4">
          <div class="w-12 h-1 bg-orion-cyan rounded-full animate-pulse"></div>
          <div class="w-12 h-1 bg-orion-amber rounded-full animate-pulse delay-75"></div>
          <div class="w-12 h-1 bg-orion-danger rounded-full animate-pulse delay-150"></div>
        </div>
      </div>
    </div>
  `
})
export class OrdersComponent {}
