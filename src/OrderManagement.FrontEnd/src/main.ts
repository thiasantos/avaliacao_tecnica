import { platformBrowser } from '@angular/platform-browser';
import { OrdersModule } from './app/app-module';

platformBrowser().bootstrapModule(OrdersModule, {
  ngZoneEventCoalescing: true,
})
  .catch(err => console.error(err));
