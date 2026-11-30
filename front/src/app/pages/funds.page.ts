import { DecimalPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService, Fund } from '../core/api.service';

@Component({
  selector: 'app-funds',
  imports: [DecimalPipe, RouterLink],
  template: `
    <div class="page-head">
      <h1>Gamme de fonds</h1>
      <label class="toggle">
        <input type="checkbox" [checked]="slow()" (change)="toggleSlow()" />
        Données temps réel <small>(lent)</small>
      </label>
    </div>

    @if (loading()) {
      <p class="muted">Chargement des valeurs liquidatives…</p>
    }

    <table class="grid">
      <thead>
        <tr><th>Fonds</th><th>ISIN</th><th>Classe</th><th>SRI</th><th class="num">VL</th><th class="num">Perf. 30j</th><th></th></tr>
      </thead>
      <tbody>
        @for (f of funds(); track f.id) {
          <tr>
            <td>{{ f.name }}</td>
            <td class="mono">{{ f.isin }}</td>
            <td>{{ f.assetClass }}</td>
            <td><span class="sri">{{ f.sri }}</span></td>
            <td class="num">{{ f.nav | number: '1.2-2' }} €</td>
            <td class="num" [class.neg]="f.perf30d < 0">{{ f.perf30d | number: '1.2-2' }} %</td>
            <td class="actions">
              <button class="ghost" (click)="showLastNav(f)">Dernière VL</button>
              <a class="btn" [routerLink]="['/souscription', f.id]">Souscrire</a>
            </td>
          </tr>
        }
      </tbody>
    </table>

    @if (lastNav()) {
      <p class="info">{{ lastNav() }}</p>
    }
  `,
})
export class FundsPage {
  private readonly api = inject(ApiService);
  protected readonly funds = signal<Fund[]>([]);
  protected readonly loading = signal(false);
  protected readonly slow = signal(false);
  protected readonly lastNav = signal('');

  constructor() {
    this.load();
  }

  protected toggleSlow(): void {
    this.slow.update((v) => !v);
    this.load();
  }

  /**
   * FRONT-END DEMO BUG: the API does not return `history`, so `.at(-1)` throws
   * "Cannot read properties of undefined (reading 'at')". Caught by Sentry's ErrorHandler.
   */
  protected showLastNav(fund: Fund): void {
    const last = fund.history!.at(-1)!;
    this.lastNav.set(`${fund.name} : ${last.value} € au ${last.date}`);
  }

  private load(): void {
    this.loading.set(true);
    this.api.funds(this.slow()).subscribe({
      next: (f) => this.funds.set(f),
      complete: () => this.loading.set(false),
      error: () => this.loading.set(false),
    });
  }
}
