import {
  Component,
  inject,
  signal,
  computed,
  effect,
  ChangeDetectionStrategy,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ThemeService } from '../../../core/services/theme.service';
import {
  CatalogService,
  Routing,
  Operation,
  WorkCenter,
  RoutingStep,
} from '../../../core/services/catalog.service';
import { RouteGraphComponent } from '../../../shared/components/route-graph/route-graph.component';

@Component({
  selector: 'app-routings',
  standalone: true,
  imports: [CommonModule, FormsModule, RouteGraphComponent],
  templateUrl: './routings.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrls: ['./routings.component.scss'],
})
export class RoutingsComponent {
  public themeService = inject(ThemeService);
  private catalogService = inject(CatalogService);

  // State
  public viewMode = signal<'list' | 'designer'>('list');
  public routings = signal<Routing[]>([]);
  public operations = signal<Operation[]>([]);
  public workCenters = signal<WorkCenter[]>([]);
  public isLoading = signal<boolean>(false);

  // Designer State
  public newRouting = signal<Partial<Routing>>({
    name: '',
    code: '',
    steps: [],
  });

  public currentStep = signal<Partial<RoutingStep>>({
    sequence: 10,
    operationId: '',
    workCenterId: '',
    standardTime: 0,
    requiredSequences: [],
  });

  // Mermaid Definition computed from newRouting
  public mermaidDefinition = computed(() => {
    const steps = this.newRouting().steps || [];
    if (steps.length === 0) return 'graph TD\n  Start((Inicio))';

    let def = 'graph TD\n';

    // Add nodes
    steps.forEach((step) => {
      const op = this.operations().find((o) => o.id === step.operationId);
      const wc = this.workCenters().find((w) => w.id === step.workCenterId);
      const label = op ? `${op.name}<br/>(${wc?.name || 'WC'})` : `Paso ${step.sequence}`;
      def += `  S${step.sequence}["${label}"]\n`;
    });

    // Add edges based on requiredSequences
    steps.forEach((step) => {
      if (step.requiredSequences && step.requiredSequences.length > 0) {
        step.requiredSequences.forEach((reqSeq) => {
          def += `  S${reqSeq} --> S${step.sequence}\n`;
        });
      } else {
        // If no requirements, it might be a starting point
        // Or we can connect it from a virtual Start node if it's the first one
        const isFirst = !steps.some((s) => s.requiredSequences?.includes(step.sequence));
        // For simplicity in the designer, we only show defined connections
      }
    });

    return def;
  });

  constructor() {
    this.loadInitialData();
  }

  async loadInitialData() {
    this.isLoading.set(true);
    try {
      this.catalogService.getRoutings().subscribe((data) => this.routings.set(data));
      this.catalogService.getOperations().subscribe((data) => this.operations.set(data));
      this.catalogService.getWorkCenters().subscribe((data) => this.workCenters.set(data));
    } finally {
      this.isLoading.set(false);
    }
  }

  enterDesigner() {
    this.newRouting.set({
      name: '',
      code: `RT-${Math.floor(Math.random() * 10000)}`,
      steps: [],
    });
    this.viewMode.set('designer');
  }

  addStep() {
    const step = { ...this.currentStep() } as RoutingStep;
    if (!step.operationId || !step.workCenterId) return;

    const updatedRouting = { ...this.newRouting() };
    updatedRouting.steps = [...(updatedRouting.steps || []), step];

    this.newRouting.set(updatedRouting);

    // Reset current step for next one
    const nextSeq = Math.max(...(updatedRouting.steps.map((s) => s.sequence) || [0])) + 10;
    this.currentStep.set({
      sequence: nextSeq,
      operationId: '',
      workCenterId: '',
      standardTime: 0,
      requiredSequences: [],
    });
  }

  removeStep(index: number) {
    const updatedRouting = { ...this.newRouting() };
    if (updatedRouting.steps) {
      updatedRouting.steps.splice(index, 1);
      this.newRouting.set(updatedRouting);
    }
  }

  saveRouting() {
    if (!this.newRouting().name || (this.newRouting().steps?.length || 0) === 0) return;

    this.isLoading.set(true);
    this.catalogService.createRouting(this.newRouting()).subscribe({
      next: () => {
        this.loadInitialData();
        this.viewMode.set('list');
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Save failed', err);
        this.isLoading.set(false);
      },
    });
  }

  cancelDesigner() {
    this.viewMode.set('list');
  }

  getOperationName(id: string): string {
    return this.operations().find((o) => o.id === id)?.name || 'Desconocida';
  }

  getWorkCenterName(id: string): string {
    return this.workCenters().find((w) => w.id === id)?.name || 'Desconocido';
  }
}
