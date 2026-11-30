import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { PARTNERS, PartnerService } from './core/partner.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <header class="topbar">
      <div class="brand">Espace Partenaires <span class="tag">démo Sentry</span></div>
      <nav>
        <a routerLink="/fonds" routerLinkActive="active">Fonds</a>
        <a routerLink="/portefeuille" routerLinkActive="active">Portefeuille</a>
      </nav>
      <label class="partner">
        Connecté en tant que
        <select [value]="partner.current().id" (change)="partner.select($any($event.target).value)">
          @for (p of partners; track p.id) {
            <option [value]="p.id">{{ p.name }} ({{ p.segmentLabel }})</option>
          }
        </select>
      </label>
    </header>
    <main><router-outlet /></main>
  `,
})
export class App {
  protected readonly partner = inject(PartnerService);
  protected readonly partners = PARTNERS;
}
