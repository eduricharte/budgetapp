import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="login-page">
      <div class="login-container glass-card">
        <h1>BudgetApp</h1>
        <form (ngSubmit)="onSubmit()">
          <input type="password" [(ngModel)]="password" name="password" placeholder="Contraseña" required />
          <button type="submit" class="btn-primary">Entrar</button>
        </form>
        @if (error()) {
          <p class="error">{{ error() }}</p>
        }
      </div>
    </div>
  `,
  styles: [`
    .login-page { min-height: 100vh; display: flex; align-items: center; justify-content: center; padding: 1rem; }
    .login-container { width: 100%; max-width: 340px; padding: 2.5rem 2rem; text-align: center; }
    .login-container h1 { margin: 0 0 1.5rem; font-size: 1.7rem; }
    form { display: flex; flex-direction: column; gap: 1rem; }
    button { width: 100%; }
    .error { color: var(--negative-solid); margin-top: 1rem; font-size: 0.88rem; }
  `]
})
export class LoginComponent {
  password = '';
  error = signal<string | null>(null);

  constructor(private authService: AuthService, private router: Router) {}

  onSubmit(): void {
    this.authService.login(this.password).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: () => this.error.set('Contraseña incorrecta')
    });
  }
}
