import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api-config';
import { IncomeEntry } from '../../shared/models/models';

@Injectable({ providedIn: 'root' })
export class IncomeService {
  constructor(private http: HttpClient) {}

  create(data: { monto: number; fecha: string; tipo: number }): Observable<IncomeEntry> {
    return this.http.post<IncomeEntry>(`${API_BASE_URL}/income`, data);
  }
}
