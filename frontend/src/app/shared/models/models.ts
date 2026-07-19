export enum IncomeType {
  Fijo = 0,
  Variable = 1,
  Imprevisto = 2
}

export interface IncomeEntry {
  id: string;
  monto: number;
  fecha: string;
  tipo: IncomeType;
}

export interface PaymentPlan {
  paymentId: string;
  categoryId?: string;
  categoryNombre?: string;
  debtId?: string;
  debtNombre?: string;
  montoPlaneado: number;
  montoPagado?: number;
  status: number;
}

export interface AllocationResult {
  allocationId: string;
  fecha: string;
  planes: PaymentPlan[];
  sobrante: number;
}

export interface AllocationSummary {
  id: string;
  fecha: string;
  ingreso: number;
  totalPagado: number;
}

export interface Balance {
  disponibleReal: number;
  comprometidoPendiente: number;
  libreDeVerdad: number;
}

export interface Debt {
  id: string;
  nombre: string;
  saldoTotal: number;
  pagoMensual: number;
  prioridad: number;
  orden: number;
}

export interface Category {
  id: string;
  nombre: string;
  prioridad: number;
  orden: number;
  montoObjetivo: number;
}
