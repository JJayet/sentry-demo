import { DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, numberAttribute, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import * as Sentry from '@sentry/angular';
import { ApiService } from '../core/api.service';

@Component({
  selector: 'app-subscribe',
  imports: [FormsModule, RouterLink, DecimalPipe],
  template: `
    <a routerLink="/fonds" class="back">← Retour aux fonds</a>
    <h1>Souscription</h1>
    <form class="card" (ngSubmit)="submit()">
      <label>Montant (€)
        <input type="number" name="amount" min="100" step="100" [(ngModel)]="amount" required />
      </label>
      <button type="submit" [disabled]="pending()">{{ pending() ? 'Envoi…' : 'Valider la souscription' }}</button>
    </form>

    @if (result(); as r) {
      <p class="ok">Ordre enregistré : {{ r.shares | number: '1.4-4' }} parts de {{ r.isin }}.</p>
    }
    @if (error()) {
      <p class="err">{{ error() }}</p>
    }
  `,
})
export class SubscribePage {
  readonly id = input.required({ transform: numberAttribute });
  private readonly api = inject(ApiService);
  protected amount = 10000;
  protected readonly pending = signal(false);
  protected readonly result = signal<{ isin: string; shares: number } | null>(null);
  protected readonly error = signal('');

  protected submit(): void {
    this.pending.set(true);
    this.error.set('');
    this.result.set(null);
    Sentry.logger.info('Subscription submitted', { fundId: this.id(), amount: this.amount });

    this.api.subscribe(this.id(), this.amount).subscribe({
      next: (r) => {
        this.result.set(r);
        this.pending.set(false);
      },
      error: (e: HttpErrorResponse) => {
        // The backend error is already in Sentry (same trace). The front only shows a message.
        this.error.set(`Erreur technique (${e.status}). Merci de réessayer plus tard.`);
        this.pending.set(false);
      },
    });
  }
}
