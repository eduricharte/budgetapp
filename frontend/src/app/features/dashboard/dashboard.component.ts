import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { NavComponent } from '../../shared/nav/nav.component';
import { AllocationsService } from '../../core/api/allocations.service';
import { AllocationSummary, Balance } from '../../shared/models/models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, NavComponent],
  template: `
    <app-nav></app-nav>
    <div class="dashboard">
      @if (balance()) {
        <div class="balance-cards">
          <div class="card glass-card">
            <span>Disponible real</span>
            <strong>{{ balance()!.disponibleReal | currency:'MXN' }}</strong>
          </div>
          <div class="card glass-card warn">
            <span>Comprometido</span>
            <strong>{{ balance()!.comprometidoPendiente | currency:'MXN' }}</strong>
          </div>
          <div class="card glass-card highlight">
            <span>Libre de verdad</span>
            <strong>{{ balance()!.libreDeVerdad | currency:'MXN' }}</strong>
          </div>
        </div>
        <a [routerLink]="['/allocations', latestAllocationId()]" class="btn-secondary">Ver detalle de esta quincena</a>
      }

      <h2>Historial</h2>
      <table class="glass-table">
        <tr><th>Fecha</th><th>Ingreso</th><th>Pagado</th></tr>
        @for (a of history(); track a.id) {
          <tr>
            <td>{{ a.fecha }}</td>
            <td>{{ a.ingreso | currency:'MXN' }}</td>
            <td>{{ a.totalPagado | currency:'MXN' }}</td>
          </tr>
        }
      </table>
    </div>
  `,
  styles: [`
    .dashboard { max-width: 780px; margin: 0 auto; padding: 0 1.25rem 3rem; }
    .balance-cards { display: flex; gap: 1rem; margin: 1.5rem 0; flex-wrap: wrap; }
    .card { flex: 1; min-width: 160px; padding: 1.3rem; text-align: center; }
    .card span { display: block; font-size: 0.78rem; color: var(--text-secondary); text-transform: uppercase; letter-spacing: 0.05em; }
    .card strong { font-size: 1.6rem; display: block; margin-top: 0.4rem; }
    .card.highlight { background: var(--accent-gradient); color: white; }
    .card.highlight span { color: rgba(255,255,255,0.85); }
    .card.warn strong { color: var(--negative-solid); }
    h2 { margin-top: 2.25rem; font-size: 1.15rem; }
  `]
})
export class DashboardComponent implements OnInit {
  history = signal<AllocationSummary[]>([]);
  balance = signal<Balance | null>(null);
  latestAllocationId = signal<string | null>(null);

  constructor(private allocationsService: AllocationsService) {}

  ngOnInit(): void {
    this.allocationsService.getHistory().subscribe(history => {
      this.history.set(history);
      if (history.length > 0) {
        const latest = history[0];
        this.latestAllocationId.set(latest.id);
        this.allocationsService.getBalance(latest.id).subscribe(balance => this.balance.set(balance));
      }
    });
  }
}
