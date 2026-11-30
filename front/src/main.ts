import { bootstrapApplication } from '@angular/platform-browser';
import * as Sentry from '@sentry/angular';
import { appConfig } from './app/app.config';
import { App } from './app/app';
import { sentryEnv } from './environments/sentry-env';

// Full sampling everywhere except real production (development and the "demo" build).
const isProd = sentryEnv.environment === 'production';

Sentry.init({
  dsn: sentryEnv.dsn,
  release: sentryEnv.release,
  environment: sentryEnv.environment,
  integrations: [
    Sentry.browserTracingIntegration(),
    Sentry.replayIntegration({ maskAllText: false, blockAllMedia: false }),
    Sentry.feedbackIntegration({
      colorScheme: 'light',
      triggerLabel: 'Signaler un problème',
      formTitle: 'Signaler un problème',
      submitButtonLabel: 'Envoyer',
      messagePlaceholder: 'Que s’est-il passé ?',
    }),
  ],
  // 100% of traces locally so every demo click shows up; 10% in production.
  tracesSampleRate: isProd ? 0.1 : 1.0,
  // Same-origin /api calls (proxied to the .NET backend) carry the trace headers.
  tracePropagationTargets: ['localhost', /^\/api\//],
  // Demo: record every session. In production: 0.1 and 1.0 on error.
  replaysSessionSampleRate: isProd ? 0.1 : 1.0,
  replaysOnErrorSampleRate: 1.0,
});

bootstrapApplication(App, appConfig).catch((err) => console.error(err));
