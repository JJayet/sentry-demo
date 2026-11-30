import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export interface Fund {
  id: number;
  name: string;
  isin: string;
  assetClass: string;
  sri: number;
  nav: number;
  perf30d: number;
  /** Not returned by the API: reading it is the front-end demo bug. */
  history?: { date: string; value: number }[];
}

export interface Portfolio {
  partnerId: string;
  name: string;
  total: number;
  lines: { fund: string; shares: number; value: number }[];
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);

  funds(slow = false) {
    return this.http.get<Fund[]>(slow ? '/api/funds/slow' : '/api/funds');
  }

  subscribe(fundId: number, amount: number) {
    return this.http.post<{ isin: string; amount: number; shares: number }>('/api/subscriptions', {
      fundId,
      amount,
    });
  }

  portfolio(partnerId: string) {
    return this.http.get<Portfolio>(`/api/partners/${partnerId}/portfolio`);
  }
}
