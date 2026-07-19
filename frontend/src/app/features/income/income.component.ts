import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NavComponent } from '../../shared/nav/nav.component';
import { IncomeService } from '../../core/api/income.service';
import { AllocationsService } from '../../core/api/allocations.service';

@Component({
  selector: 'app-income',
  standalone: true,
  imports: [FormsModule, NavComponent],
  template: `
    <app-nav></app-nav>
    <div class="page-narrow">
      <div class="glass-card form-card">
        <h1>Registrar ingreso</h1>
        <form (ngSubmit)="onSubmit()">
          <label>Monto</label>
          <input type="number" [(ngModel)]="monto" name="monto" required />

          <label>Fecha</label>
          <input type="date" [(ngModel)]="fecha" name="fecha" required />

          <label>Tipo</label>
          <select [(ngModel)]="tipo" name="tipo">
            <option [ngValue]="0">Fijo</option>
            <option [ngValue]="1">Variable</option>
            <option [ngValue]="2">Imprevisto</option>
          </select>

          <button type="submit" class="btn-primary">Registrar y calcular</button>
        </form>
      </div>
    </div>
  `,
  styles: [`
    .page-narrow { max-width: 380px; margin: 0 auto; padding: 0 1rem; }
    .form-card { padding: 2rem; }
    .form-card h1 { margin-top: 0; font-size: 1.4rem; }
    label { display: block; margin-top: 1rem; font-size: 0.8rem; color: var(--text-secondary); }
    input, select { width: 100%; margin-top: 0.3rem; }
    button { width: 100%; margin-top: 1.6rem; }
  `]
})
export class IncomeComponent {
  monto = 0;
  fecha = '';
  tipo = 1;

  constructor(
    private incomeService: IncomeService,
    private allocationsService: AllocationsService,
    private router: Router
  ) {}

  onSubmit(): void {
    this.incomeService.create({ monto: this.monto, fecha: this.fecha, tipo: this.tipo }).subscribe(income => {
      this.allocationsService.calculate(income.id).subscribe(allocation => {
        this.router.navigate(['/allocations', allocation.allocationId]);
      });
    });
  }
}
