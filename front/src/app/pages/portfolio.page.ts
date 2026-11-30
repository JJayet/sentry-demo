import { DecimalPipe } from '@angular/common';
import { Component, effect, inject, signal } from '@angular/core';
import { ApiService, Portfolio } from '../core/api.service';
import { PartnerService } from '../core/partner.service';

@Component({
  selector: 'app-portfolio',
  imports: [DecimalPipe],
  template: `
    @if (portfolio(); as p) {
      <h1>Portefeuille · {{ p.name }}</h1>
      <p class="total">Encours total : <strong>{{ p.total | number: '1.2-2' }} €</strong></p>
      <table class="grid">
        <thead><tr><th>Fonds</th><th class="num">Parts</th><th class="num">Valorisation</th></tr></thead>
        <tbody>
          @for (l of p.lines; track l.fund) {
            <tr><td>{{ l.fund }}</td><td class="num">{{ l.shares }}</td><td class="num">{{ l.value | number: '1.2-2' }} €</td></tr>
          }
        </tbody>
      </table>
    } @else {
      <p class="muted">Chargement…</p>
    }
  `,
})
export class PortfolioPage {
  private readonly api = inject(ApiService);
  private readonly partner = inject(PartnerService);
  protected readonly portfolio = signal<Portfolio | null>(null);

  constructor() {
    effect(() => {
      const id = this.partner.current().id;
      this.portfolio.set(null);
      this.api.portfolio(id).subscribe((p) => this.portfolio.set(p));
    });
  }
}
