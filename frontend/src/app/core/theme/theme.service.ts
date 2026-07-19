import { Injectable, signal, effect } from '@angular/core';

const THEME_KEY = 'budgetapp_theme';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  dark = signal<boolean>(localStorage.getItem(THEME_KEY) === 'dark');

  constructor() {
    effect(() => {
      document.body.setAttribute('data-theme', this.dark() ? 'dark' : 'light');
      localStorage.setItem(THEME_KEY, this.dark() ? 'dark' : 'light');
    });
  }

  toggleDark(): void {
    this.dark.update(v => !v);
  }
}
