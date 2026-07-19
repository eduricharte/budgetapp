import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { NavComponent } from '../../shared/nav/nav.component';
import { AllocationsService } from '../../core/api/allocations.service';
import { PaymentsService } from '../../core/api/payments.service';
import { AllocationResult } from '../../shared/models/models';

@Component({
  selector: 'app-allocation-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, NavComponent],
  template: `
    <app-nav></app-nav>
    <div class="detail">
      @if (allocation()) {
        <h1>Quincena {{ allocation()!.fecha }}</h1>
        <p class="subtotal">Sobrante sin asignar: <strong>{{ allocation()!.sobrante | currency:'MXN' }}</strong></p>

        <table class="glass-table">
          <tr><th>Concepto</th><th>Planeado</th><th>Estado</th><th></th></tr>
          @for (p of allocation()!.planes; track p.paymentId) {
            <tr>
              <td>{{ p.categoryNombre || p.debtNombre }}</td>
              <td>{{ p.montoPlaneado | currency:'MXN' }}</td>
              <td>
                @if (p.status === 1) {
                  <span class="stamp">Pagado {{ p.montoPagado | currency:'MXN' }}</span>
                } @else {
                  Pendiente
                }
              </td>
              <td>
                @if (p.status === 0) {
                  <input type="number" [(ngModel)]="montos[p.paymentId]" placeholder="Monto" />
                  <button (click)="confirm(p.paymentId)" class="btn-primary btn-sm">Confirmar</button>
                }
              </td>
            </tr>
          }
        </table>
      }
    </div>
  `,
  styles: [`
    .detail { max-width: 780px; margin: 0 auto; padding: 0 1.25rem 3rem; }
    .subtotal { color: var(--text-secondary); }
    .subtotal strong { color: var(--text-primary); }
    input { width: 100px; margin-right: 0.5rem; }
  `]
})
export class AllocationDetailComponent implements OnInit {
  allocation = signal<AllocationResult | null>(null);
  montos: Record<string, number> = {};
  private id!: string;

  constructor(
    private route: ActivatedRoute,
    private allocationsService: AllocationsService,
    private paymentsService: PaymentsService
  ) {}

  ngOnInit(): void {
    this.id = this.route.snapshot.paramMap.get('id')!;
    this.load();
  }

  load(): void {
    this.allocationsService.getById(this.id).subscribe(a => this.allocation.set(a));
  }

  confirm(paymentId: string): void {
    const monto = this.montos[paymentId];
    if (!monto) return;
    const fechaPago = new Date().toISOString().slice(0, 10);
    this.paymentsService.confirm(paymentId, { montoPagado: monto, fechaPago }).subscribe(() => this.load());
  }
}
