import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api-config';
import { Debt } from '../../shared/models/models';

@Injectable({ providedIn: 'root' })
export class DebtsService {
  constructor(private http: HttpClient) {}

  getAll(): Observable<Debt[]> {
    return this.http.get<Debt[]>(`${API_BASE_URL}/debts`);
  }

  create(data: Omit<Debt, 'id'>): Observable<Debt> {
    return this.http.post<Debt>(`${API_BASE_URL}/debts`, data);
  }

  update(id: string, data: Omit<Debt, 'id'>): Observable<void> {
    return this.http.put<void>(`${API_BASE_URL}/debts/${id}`, data);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${API_BASE_URL}/debts/${id}`);
  }
}
