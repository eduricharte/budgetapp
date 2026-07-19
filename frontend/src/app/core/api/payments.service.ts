import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api-config';

@Injectable({ providedIn: 'root' })
export class PaymentsService {
  constructor(private http: HttpClient) {}

  confirm(id: string, data: { montoPagado: number; fechaPago: string }): Observable<void> {
    return this.http.post<void>(`${API_BASE_URL}/payments/${id}/confirm`, data);
  }
}
