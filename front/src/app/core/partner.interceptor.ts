import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { PartnerService } from './partner.service';

/** Sends the demo partner to the backend so both Sentry projects know the user. */
export const partnerInterceptor: HttpInterceptorFn = (req, next) => {
  const partner = inject(PartnerService).current();
  return next(
    req.clone({
      setHeaders: { 'X-Partner-Id': partner.id, 'X-Partner-Segment': partner.segment },
    }),
  );
};
