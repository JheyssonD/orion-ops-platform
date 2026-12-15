import {
  Component,
  Input,
  ElementRef,
  ViewChild,
  AfterViewInit,
  OnChanges,
  SimpleChanges,
  ChangeDetectionStrategy,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import mermaid from 'mermaid';

@Component({
  selector: 'app-route-graph',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div #mermaidContainer class="mermaid-container">
      <div class="mermaid">
        {{ definition }}
      </div>
    </div>
  `,
  changeDetection: ChangeDetectionStrategy.Eager,
  styles: [
    `
      .mermaid-container {
        width: 100%;
        height: 100%;
        overflow: auto;
        display: flex;
        justify-content: center;
        align-items: center;
        background: rgba(255, 255, 255, 0.03);
        border-radius: 1rem;
        padding: 1rem;
      }
    `,
  ],
})
export class RouteGraphComponent implements AfterViewInit, OnChanges {
  @Input() definition: string = '';
  @ViewChild('mermaidContainer') container!: ElementRef;

  constructor() {
    mermaid.initialize({
      startOnLoad: false,
      theme: 'dark',
      securityLevel: 'loose',
      flowchart: {
        useMaxWidth: true,
        htmlLabels: true,
        curve: 'basis',
      },
    });
  }

  ngAfterViewInit() {
    this.renderGraph();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['definition'] && !changes['definition'].firstChange) {
      this.renderGraph();
    }
  }

  private async renderGraph() {
    if (!this.definition || !this.container) return;

    try {
      const element = this.container.nativeElement;
      element.innerHTML = `<div class="mermaid">${this.definition}</div>`;
      await mermaid.run({
        nodes: [element.querySelector('.mermaid') as HTMLElement],
      });
    } catch (error) {
      console.error('Mermaid rendering failed', error);
    }
  }
}
