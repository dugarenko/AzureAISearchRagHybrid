import { Component, HostListener, OnInit, computed, inject, signal } from '@angular/core';
import { RouterModule, Router, NavigationEnd } from '@angular/router';
import { CommonModule } from '@angular/common';
import { filter, map } from 'rxjs';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatMenuModule } from '@angular/material/menu';
import { NavMenuComponent } from '../nav-menu/nav-menu.component';
import { AdminAuthService } from '../../core/services/admin-auth.service';
import { ThemeService } from '../../core/services/theme.service';
import { ColorScheme } from '../../core/models/color-scheme.model';
import { AdminI18nService } from '../../core/i18n/admin-i18n.service';
import { AdminTranslationKey } from '../../core/i18n/admin-translations';

const PAGE_TITLE_KEYS: Record<string, AdminTranslationKey> = {
  '/dashboard': 'page.dashboard',
  '/data-sources': 'page.dataSources',
  '/import-jobs': 'page.importJobs',
  '/rag-settings': 'page.ragSettings',
  '/prompt-templates': 'page.promptTemplates',
  '/document-reviews': 'page.documentReviews',
  '/ai-models': 'page.aiModels',
  '/search-indexes': 'page.searchIndexes',
  '/diagnostics': 'page.diagnostics',
  '/change-password': 'page.changePassword'
};

const FALLBACK_LIGHT_SCHEME: ColorScheme = {
  name: 'light',
  displayName: 'Light',
  primaryColor: '#2563EB',
  accentColor: '#0891B2',
  sidenavColor: '#F8FAFC',
  isDark: false
};

const FALLBACK_DARK_SCHEME: ColorScheme = {
  name: 'dark',
  displayName: 'Dark',
  primaryColor: '#60A5FA',
  accentColor: '#22D3EE',
  sidenavColor: '#0B1220',
  isDark: true
};

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatSidenavModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatTooltipModule,
    MatMenuModule,
    NavMenuComponent
  ],
  templateUrl: './admin-layout.component.html',
  styleUrl: './admin-layout.component.scss'
})
export class AdminLayoutComponent implements OnInit {
  private readonly authService = inject(AdminAuthService);
  private readonly router = inject(Router);
  readonly i18n = inject(AdminI18nService);
  readonly themeService = inject(ThemeService);

  readonly isMobile = signal(window.innerWidth < 768);
  readonly pageTitle = signal(this.i18n.t('page.dashboard'));
  readonly colorSchemes = signal<ColorScheme[]>([FALLBACK_LIGHT_SCHEME, FALLBACK_DARK_SCHEME]);
  readonly locales = this.i18n.supportedLocales;

  readonly userEmail = computed(() => this.authService.currentUser()?.email ?? '');
  readonly currentTheme = this.themeService.currentThemeName;
  readonly currentLocale = this.i18n.currentLocale;

  @HostListener('window:resize')
  onResize(): void {
    this.isMobile.set(window.innerWidth < 768);
  }

  ngOnInit(): void {
    this.themeService.initialize();
    this.i18n.initialize();

    this.router.events
      .pipe(
        filter(event => event instanceof NavigationEnd),
        map((event: NavigationEnd) => event.urlAfterRedirects)
      )
      .subscribe(url => {
        const base = '/' + url.split('/')[1];
        this.pageTitle.set(this.resolvePageTitle(base));
      });

    const base = '/' + this.router.url.split('/')[1];
    this.pageTitle.set(this.resolvePageTitle(base));
  }

  selectTheme(scheme: ColorScheme): void {
    this.themeService.selectTheme(scheme);
  }

  selectLocale(locale: string): void {
    this.i18n.setLocale(locale);
    const base = '/' + this.router.url.split('/')[1];
    this.pageTitle.set(this.resolvePageTitle(base));
  }

  getLocaleLabel(locale: string): string {
    return this.i18n.t(`language.${locale}` as AdminTranslationKey);
  }

  getThemeDisplayName(scheme: ColorScheme): string {
    const key = scheme.isDark ? 'toolbar.theme.dark' : 'toolbar.theme.light';
    return this.i18n.t(key);
  }

  isSchemeSelected(scheme: ColorScheme): boolean {
    const isDarkTheme = this.currentTheme() === 'dark';
    return scheme.isDark === isDarkTheme;
  }

  onChangePassword(): void {
    this.router.navigate(['/change-password']);
  }

  onLogout(): void {
    this.authService.logout();
  }

  private resolvePageTitle(route: string): string {
    const key = PAGE_TITLE_KEYS[route] ?? 'app.title';
    return this.i18n.t(key);
  }
}
