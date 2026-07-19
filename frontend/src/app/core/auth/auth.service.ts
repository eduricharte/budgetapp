import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { API_BASE_URL } from '../api/api-config';

const TOKEN_KEY = 'budgetapp_token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private tokenSignal = signal<string | null>(sessionStorage.getItem(TOKEN_KEY));

  constructor(private http: HttpClient) {}

  login(password: string): Observable<{ token: string }> {
    return this.http.post<{ token: string }>(`${API_BASE_URL}/auth/login`, { password }).pipe(
      tap(response => {
        this.tokenSignal.set(response.token);
        sessionStorage.setItem(TOKEN_KEY, response.token);
      })
    );
  }

  logout(): void {
    this.tokenSignal.set(null);
    sessionStorage.removeItem(TOKEN_KEY);
  }

  getToken(): string | null {
    return this.tokenSignal();
  }

  isAuthenticated(): boolean {
    return this.tokenSignal() !== null;
  }
}
