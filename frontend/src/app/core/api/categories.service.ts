import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api-config';
import { Category } from '../../shared/models/models';

@Injectable({ providedIn: 'root' })
export class CategoriesService {
  constructor(private http: HttpClient) {}

  getAll(): Observable<Category[]> {
    return this.http.get<Category[]>(`${API_BASE_URL}/categories`);
  }

  create(data: Omit<Category, 'id'>): Observable<Category> {
    return this.http.post<Category>(`${API_BASE_URL}/categories`, data);
  }

  update(id: string, data: Omit<Category, 'id'>): Observable<void> {
    return this.http.put<void>(`${API_BASE_URL}/categories/${id}`, data);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${API_BASE_URL}/categories/${id}`);
  }
}
