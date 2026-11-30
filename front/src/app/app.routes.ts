import { Routes } from '@angular/router';
import { FundsPage } from './pages/funds.page';
import { SubscribePage } from './pages/subscribe.page';
import { PortfolioPage } from './pages/portfolio.page';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'fonds' },
  { path: 'fonds', component: FundsPage, title: 'Fonds' },
  { path: 'souscription/:id', component: SubscribePage, title: 'Souscription' },
  { path: 'portefeuille', component: PortfolioPage, title: 'Portefeuille' },
];
