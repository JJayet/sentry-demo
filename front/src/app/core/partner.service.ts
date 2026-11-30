import { Injectable, signal } from '@angular/core';
import * as Sentry from '@sentry/angular';

export interface DemoPartner {
  id: string;
  name: string;
  /** ASCII code: it travels in an HTTP header and becomes a Sentry tag. */
  segment: string;
  segmentLabel: string;
}

export const PARTNERS: DemoPartner[] = [
  { id: 'CGP-0042', name: 'Cabinet Démo Conseil', segment: 'cgp', segmentLabel: 'CGP' },
  { id: 'BANK-0007', name: 'Banque Privée Démo', segment: 'private-bank', segmentLabel: 'Banque privée' },
];

/** The "logged-in" partner. Pushed to Sentry so issues show who is affected. */
@Injectable({ providedIn: 'root' })
export class PartnerService {
  readonly current = signal<DemoPartner>(PARTNERS[0]);

  constructor() {
    this.apply(PARTNERS[0]);
  }

  select(id: string): void {
    const partner = PARTNERS.find((p) => p.id === id) ?? PARTNERS[0];
    this.current.set(partner);
    this.apply(partner);
  }

  private apply(p: DemoPartner): void {
    Sentry.setUser({ id: p.id, username: p.name });
    Sentry.setTag('partner.segment', p.segment);
  }
}
