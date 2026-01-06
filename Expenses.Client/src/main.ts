import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';
import { Footer } from './app/components/footer/footer';
import { Header } from './app/components/header/header';
import { TransactionList } from './app/components/transaction-list/transaction-list';

bootstrapApplication(App, appConfig)
  .catch((err) => console.error(err));
