import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api-config';
import { AllocationResult, AllocationSummary, Balance } from '../../shared/models/models';

@Injectable({ providedIn: 'root' })
export class AllocationsService {
  constructor(private http: HttpClient) {}

  calculate(incomeId: string): Observable<AllocationResult> {
    return this.http.post<AllocationResult>(`${API_BASE_URL}/allocations/calculate`, { incomeId });
  }

  getById(id: string): Observable<AllocationResult> {
    return this.http.get<AllocationResult>(`${API_BASE_URL}/allocations/${id}`);
  }

  getHistory(): Observable<AllocationSummary[]> {
    return this.http.get<AllocationSummary[]>(`${API_BASE_URL}/allocations/history`);
  }

  getBalance(id: string): Observable<Balance> {
    return this.http.get<Balance>(`${API_BASE_URL}/allocations/${id}/balance`);
  }
}
