import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { ThemeService } from '../../core/theme/theme.service';

@Component({
  selector: 'app-nav',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  template: `
    <header class="nav glass-card">
      <a routerLink="/dashboard" class="brand">BudgetApp</a>

      <button class="hamburger" (click)="open.set(!open())" [attr.aria-expanded]="open()" aria-label="Abrir menú">
        <span></span><span></span><span></span>
      </button>

      <nav class="links" [class.open]="open()">
        <a routerLink="/dashboard" routerLinkActive="active">Dashboard</a>
        <a routerLink="/income" routerLinkActive="active">Ingreso</a>
        <a routerLink="/debts" routerLinkActive="active">Deudas</a>
        <a routerLink="/categories" routerLinkActive="active">Categorías</a>

        <button
          class="theme-toggle"
          (click)="theme.toggleDark()"
          [attr.aria-pressed]="theme.dark()"
          [attr.aria-label]="theme.dark() ? 'Cambiar a modo claro' : 'Cambiar a modo oscuro'"
        >
          <span class="track" [class.on]="theme.dark()">
            <span class="thumb"></span>
          </span>
        </button>
      </nav>
    </header>
  `,
  styles: [`
    .nav {
      max-width: 780px;
      margin: 1.5rem auto 2rem;
      padding: 0.85rem 1.25rem;
      display: flex;
      align-items: center;
      justify-content: space-between;
      position: sticky;
      top: 1rem;
      z-index: 20;
    }
    .brand { font-weight: 800; font-size: 1.15rem; text-decoration: none; color: var(--text-primary); }
    .hamburger { display: none; flex-direction: column; gap: 4px; background: none; border: none; cursor: pointer; padding: 0.4rem; }
    .hamburger span { width: 20px; height: 2px; background: var(--text-primary); border-radius: 2px; }
    .links { display: flex; align-items: center; gap: 1.1rem; flex-wrap: wrap; }
    .links a { color: var(--text-secondary); text-decoration: none; font-size: 0.92rem; font-weight: 500; padding: 0.3rem 0; border-bottom: 2px solid transparent; transition: color 0.15s ease, border-color 0.15s ease; }
    .links a:hover, .links a.active { color: var(--text-primary); border-color: var(--accent-solid); }

    .theme-toggle { background: none; border: none; cursor: pointer; padding: 0; margin-left: 0.5rem; padding-left: 1rem; border-left: 1px solid var(--glass-border); }
    .track {
      display: block;
      width: 46px;
      height: 24px;
      border-radius: 999px;
      background: rgba(91, 107, 130, 0.3);
      border: 1px solid var(--glass-border);
      position: relative;
      box-shadow: inset 0 1px 3px rgba(0,0,0,0.15);
    }
    .track.on { background: var(--accent-gradient); }
    .thumb {
      position: absolute;
      top: 2px;
      left: 2px;
      width: 18px;
      height: 18px;
      border-radius: 50%;
      background: white;
      box-shadow: 0 1px 4px rgba(0,0,0,0.35);
      transition: transform 0.25s cubic-bezier(.4,0,.2,1);
    }
    .track.on .thumb { transform: translateX(22px); }

    @media (max-width: 680px) {
      .nav { position: relative; }
      .hamburger { display: flex; }
      .links { display: none; position: absolute; top: 100%; left: 0; right: 0; margin-top: 0.5rem; flex-direction: column; align-items: flex-start; background: var(--glass-bg-strong); backdrop-filter: blur(var(--glass-blur)); border: 1px solid var(--glass-border); border-radius: var(--radius-md); padding: 1rem; gap: 0.8rem; }
      .links.open { display: flex; }
      .theme-toggle { border-left: none; padding-left: 0; margin-left: 0; padding-top: 0.6rem; border-top: 1px solid var(--glass-border); width: 100%; }
    }
  `]
})
export class NavComponent {
  open = signal(false);
  constructor(public theme: ThemeService) {}
}
