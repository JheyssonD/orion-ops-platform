import {
  Component,
  inject,
  OnInit,
  signal,
  OnDestroy,
  HostListener,
  ChangeDetectionStrategy,
} from '@angular/core';
import { CommonModule, DOCUMENT } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CatalogService, Product } from '../../../core/services/catalog.service';
import { NotificationService } from '../../../core/services/notification.service';
import { ThemeService } from '../../../core/services/theme.service';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './products.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './products.component.scss',
})
export class ProductsComponent implements OnInit, OnDestroy {
  private readonly catalogService = inject(CatalogService);
  private readonly fb = inject(FormBuilder);
  private readonly notificationService = inject(NotificationService);
  private readonly document = inject(DOCUMENT);
  public readonly themeService = inject(ThemeService);

  public products = signal<Product[]>([]);
  public isLoading = signal(false);
  public isSubmitting = signal(false);
  public isModalOpen = signal(false);

  public productForm = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    sku: ['', [Validators.required, Validators.minLength(3)]],
  });

  public ngOnInit() {
    this.loadData();
  }

  private loadData() {
    this.isLoading.set(true);
    this.catalogService.getProducts().subscribe({
      next: (data) => {
        this.products.set(data);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  @HostListener('document:keydown.escape')
  public onEscKeydown() {
    if (this.isModalOpen()) {
      this.closeCreateModal();
    }
  }

  public openCreateModal() {
    this.productForm.reset();
    this.isModalOpen.set(true);
    this.document.body.style.overflow = 'hidden';
  }

  public closeCreateModal() {
    this.isModalOpen.set(false);
    this.document.body.style.overflow = 'auto';
  }

  public ngOnDestroy() {
    this.document.body.style.overflow = 'auto';
  }

  public submitCreate() {
    if (this.productForm.invalid || this.isSubmitting()) {
      this.productForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    const request = {
      name: this.productForm.value.name!,
      sku: this.productForm.value.sku!,
    };

    this.catalogService.createProduct(request).subscribe({
      next: () => {
        this.loadData();
        this.notificationService.success(
          'Producto Creado',
          'El SKU ha sido registrado en el catálogo maestro.',
        );
        this.closeCreateModal();
        this.isSubmitting.set(false);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.notificationService.error(
          'Error',
          err.error?.Message || 'No se pudo crear el producto.',
        );
      },
    });
  }
}
