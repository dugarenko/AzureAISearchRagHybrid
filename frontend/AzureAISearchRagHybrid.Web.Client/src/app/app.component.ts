import { Component, OnInit, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ClientI18nService } from './core/i18n/client-i18n.service';
import { ThemeService } from './core/services/theme.service';

@Component({
    selector: 'app-root',
    imports: [RouterOutlet],
    template: `<router-outlet />`
})
export class AppComponent implements OnInit {
  private readonly themeService = inject(ThemeService);
  private readonly i18nService = inject(ClientI18nService);

  ngOnInit(): void {
    this.i18nService.loadSupportedLocales().subscribe();
    this.themeService.initialize();
    this.i18nService.initialize();
  }
}
