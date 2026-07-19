import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NavComponent } from '../../shared/nav/nav.component';
import { CategoriesService } from '../../core/api/categories.service';
import { Category } from '../../shared/models/models';

@Component({
  selector: 'app-categories',
  standalone: true,
  imports: [CommonModule, FormsModule, NavComponent],
  template: `
    <app-nav></app-nav>
    <div class="page">
      <h1>Categorías</h1>

      <table class="glass-table">
        <tr><th>Nombre</th><th>Prioridad</th><th>Orden</th><th>Monto objetivo</th><th></th></tr>
        @for (c of categories(); track c.id) {
          <tr>
            @if (editId() === c.id) {
              <td><input [(ngModel)]="form.nombre" /></td>
              <td><input type="number" [(ngModel)]="form.prioridad" /></td>
              <td><input type="number" [(ngModel)]="form.orden" /></td>
              <td><input type="number" [(ngModel)]="form.montoObjetivo" /></td>
              <td>
                <button (click)="saveEdit(c.id)" class="btn-primary btn-sm">Guardar</button>
                <button (click)="cancelEdit()" class="btn-secondary btn-sm">Cancelar</button>
              </td>
            } @else {
              <td>{{ c.nombre }}</td>
              <td>{{ c.prioridad }}</td>
              <td>{{ c.orden }}</td>
              <td>{{ c.montoObjetivo | currency:'MXN' }}</td>
              <td>
                <button (click)="startEdit(c)" class="btn-secondary btn-sm">Editar</button>
                <button (click)="remove(c.id)" class="btn-secondary btn-sm">Eliminar</button>
              </td>
            }
          </tr>
        }
      </table>

      <div class="glass-card form-card">
        <h2>Agregar categoría</h2>
        <form (ngSubmit)="add()">
          <div class="field">
            <label for="c-nombre">Nombre</label>
            <input id="c-nombre" [(ngModel)]="newCategory.nombre" name="nombre" required />
          </div>
          <div class="field">
            <label for="c-prioridad">Prioridad</label>
            <input id="c-prioridad" type="number" [(ngModel)]="newCategory.prioridad" name="prioridad" required />
          </div>
          <div class="field">
            <label for="c-orden">Orden</label>
            <input id="c-orden" type="number" [(ngModel)]="newCategory.orden" name="orden" required />
          </div>
          <div class="field">
            <label for="c-monto">Monto objetivo</label>
            <input id="c-monto" type="number" [(ngModel)]="newCategory.montoObjetivo" name="montoObjetivo" required />
          </div>
          <button type="submit" class="btn-primary">Agregar</button>
        </form>
      </div>
    </div>
  `,
  styles: [`
    .page { max-width: 780px; margin: 0 auto; padding: 0 1.25rem 3rem; }
    table { margin-bottom: 2rem; }
    input { width: 90px; margin: 0.2rem; }
    .form-card { padding: 1.75rem; }
    .form-card h2 { margin-top: 0; font-size: 1.2rem; }
    .form-card form { display: flex; flex-wrap: wrap; gap: 0.9rem; align-items: flex-end; }
    .field { display: flex; flex-direction: column; gap: 0.3rem; }
    .field label { font-size: 0.72rem; color: var(--text-secondary); text-transform: uppercase; letter-spacing: 0.04em; }
    .form-card input { width: 150px; margin: 0; }
  `]
})
export class CategoriesComponent implements OnInit {
  categories = signal<Category[]>([]);
  editId = signal<string | null>(null);
  form: Omit<Category, 'id'> = { nombre: '', prioridad: 1, orden: 1, montoObjetivo: 0 };
  newCategory: Omit<Category, 'id'> = { nombre: '', prioridad: 1, orden: 1, montoObjetivo: 0 };

  constructor(private categoriesService: CategoriesService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.categoriesService.getAll().subscribe(categories => this.categories.set(categories));
  }

  add(): void {
    this.categoriesService.create(this.newCategory).subscribe(() => {
      this.newCategory = { nombre: '', prioridad: 1, orden: 1, montoObjetivo: 0 };
      this.load();
    });
  }

  startEdit(c: Category): void {
    this.editId.set(c.id);
    this.form = { nombre: c.nombre, prioridad: c.prioridad, orden: c.orden, montoObjetivo: c.montoObjetivo };
  }

  cancelEdit(): void {
    this.editId.set(null);
  }

  saveEdit(id: string): void {
    this.categoriesService.update(id, this.form).subscribe(() => {
      this.editId.set(null);
      this.load();
    });
  }

  remove(id: string): void {
    this.categoriesService.delete(id).subscribe(() => this.load());
  }
}
