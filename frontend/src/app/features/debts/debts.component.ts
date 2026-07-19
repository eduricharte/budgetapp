import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NavComponent } from '../../shared/nav/nav.component';
import { DebtsService } from '../../core/api/debts.service';
import { Debt } from '../../shared/models/models';

@Component({
  selector: 'app-debts',
  standalone: true,
  imports: [CommonModule, FormsModule, NavComponent],
  template: `
    <app-nav></app-nav>
    <div class="page">
      <h1>Deudas</h1>

      <table class="glass-table">
        <tr><th>Nombre</th><th>Saldo</th><th>Pago mensual</th><th>Prioridad</th><th>Orden</th><th></th></tr>
        @for (d of debts(); track d.id) {
          <tr>
            @if (editId() === d.id) {
              <td><input [(ngModel)]="form.nombre" /></td>
              <td><input type="number" [(ngModel)]="form.saldoTotal" /></td>
              <td><input type="number" [(ngModel)]="form.pagoMensual" /></td>
              <td><input type="number" [(ngModel)]="form.prioridad" /></td>
              <td><input type="number" [(ngModel)]="form.orden" /></td>
              <td>
                <button (click)="saveEdit(d.id)" class="btn-primary btn-sm">Guardar</button>
                <button (click)="cancelEdit()" class="btn-secondary btn-sm">Cancelar</button>
              </td>
            } @else {
              <td>{{ d.nombre }}</td>
              <td>{{ d.saldoTotal | currency:'MXN' }}</td>
              <td>{{ d.pagoMensual | currency:'MXN' }}</td>
              <td>{{ d.prioridad }}</td>
              <td>{{ d.orden }}</td>
              <td>
                <button (click)="startEdit(d)" class="btn-secondary btn-sm">Editar</button>
                <button (click)="remove(d.id)" class="btn-secondary btn-sm">Eliminar</button>
              </td>
            }
          </tr>
        }
      </table>

      <div class="glass-card form-card">
        <h2>Agregar deuda</h2>
        <form (ngSubmit)="add()">
          <div class="field">
            <label for="d-nombre">Nombre</label>
            <input id="d-nombre" [(ngModel)]="newDebt.nombre" name="nombre" required />
          </div>
          <div class="field">
            <label for="d-saldo">Saldo total</label>
            <input id="d-saldo" type="number" [(ngModel)]="newDebt.saldoTotal" name="saldoTotal" required />
          </div>
          <div class="field">
            <label for="d-pago">Pago mensual</label>
            <input id="d-pago" type="number" [(ngModel)]="newDebt.pagoMensual" name="pagoMensual" required />
          </div>
          <div class="field">
            <label for="d-prioridad">Prioridad</label>
            <input id="d-prioridad" type="number" [(ngModel)]="newDebt.prioridad" name="prioridad" required />
          </div>
          <div class="field">
            <label for="d-orden">Orden</label>
            <input id="d-orden" type="number" [(ngModel)]="newDebt.orden" name="orden" required />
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
export class DebtsComponent implements OnInit {
  debts = signal<Debt[]>([]);
  editId = signal<string | null>(null);
  form: Omit<Debt, 'id'> = { nombre: '', saldoTotal: 0, pagoMensual: 0, prioridad: 1, orden: 1 };
  newDebt: Omit<Debt, 'id'> = { nombre: '', saldoTotal: 0, pagoMensual: 0, prioridad: 1, orden: 1 };

  constructor(private debtsService: DebtsService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.debtsService.getAll().subscribe(debts => this.debts.set(debts));
  }

  add(): void {
    this.debtsService.create(this.newDebt).subscribe(() => {
      this.newDebt = { nombre: '', saldoTotal: 0, pagoMensual: 0, prioridad: 1, orden: 1 };
      this.load();
    });
  }

  startEdit(d: Debt): void {
    this.editId.set(d.id);
    this.form = { nombre: d.nombre, saldoTotal: d.saldoTotal, pagoMensual: d.pagoMensual, prioridad: d.prioridad, orden: d.orden };
  }

  cancelEdit(): void {
    this.editId.set(null);
  }

  saveEdit(id: string): void {
    this.debtsService.update(id, this.form).subscribe(() => {
      this.editId.set(null);
      this.load();
    });
  }

  remove(id: string): void {
    this.debtsService.delete(id).subscribe(() => this.load());
  }
}
