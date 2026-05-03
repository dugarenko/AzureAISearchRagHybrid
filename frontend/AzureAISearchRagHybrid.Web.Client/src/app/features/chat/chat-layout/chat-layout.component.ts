import {
  ChangeDetectionStrategy,
  Component,
  HostListener,
  OnInit,
  inject,
  signal
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { AuthService } from '../../../core/services/auth.service';
import { ConversationSidebarComponent } from '../conversation-sidebar/conversation-sidebar.component';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';
import { ThemeName, ThemeService } from '../../../core/services/theme.service';

@Component({
  selector: 'app-chat-layout',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    RouterModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatSidenavModule,
    MatMenuModule,
    MatTooltipModule,
    ConversationSidebarComponent
  ],
  templateUrl: './chat-layout.component.html',
  styleUrls: ['./chat-layout.component.scss']
})
export class ChatLayoutComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  readonly i18n = inject(ClientI18nService);
  private readonly themeService = inject(ThemeService);

  private static readonly SIDEBAR_WIDTH_KEY = 'sidebar-width';

  readonly isMobileView = signal(false);
  readonly sidebarOpen = signal(true);
  readonly sidebarWidth = signal(this.loadSidebarWidth());
  readonly locales = this.i18n.supportedLocales;
  readonly currentLocale = this.i18n.currentLocale;
  readonly currentTheme = this.themeService.currentThemeName;

  private _resizing = false;
  private _resizeStartX = 0;
  private _resizeStartWidth = 0;

  @HostListener('window:resize')
  onResize(): void {
    this.checkViewport();
  }

  @HostListener('document:mousemove', ['$event'])
  onDocMouseMove(event: MouseEvent): void {
    if (!this._resizing) return;
    const delta = event.clientX - this._resizeStartX;
    const newWidth = Math.min(480, Math.max(200, this._resizeStartWidth + delta));
    this.sidebarWidth.set(newWidth);
  }

  @HostListener('document:mouseup')
  onDocMouseUp(): void {
    if (!this._resizing) return;
    this._resizing = false;
    document.body.style.cursor = '';
    document.body.style.userSelect = '';
    this.saveSidebarWidth(this.sidebarWidth());
  }

  onResizeStart(event: MouseEvent): void {
    this._resizing = true;
    this._resizeStartX = event.clientX;
    this._resizeStartWidth = this.sidebarWidth();
    document.body.style.cursor = 'col-resize';
    document.body.style.userSelect = 'none';
    event.preventDefault();
  }

  private loadSidebarWidth(): number {
    const stored = localStorage.getItem(ChatLayoutComponent.SIDEBAR_WIDTH_KEY);
    if (stored) {
      const parsed = parseInt(stored, 10);
      if (!isNaN(parsed) && parsed >= 200 && parsed <= 480) {
        return parsed;
      }
    }
    return 272;
  }

  private saveSidebarWidth(width: number): void {
    localStorage.setItem(ChatLayoutComponent.SIDEBAR_WIDTH_KEY, String(width));
  }

  ngOnInit(): void {
    this.checkViewport();
  }

  toggleSidebar(): void {
    this.sidebarOpen.update(open => !open);
  }

  selectLocale(locale: string): void {
    this.i18n.setLocale(locale);
  }

  selectTheme(theme: ThemeName): void {
    this.themeService.setTheme(theme);
  }

  getLocaleLabel(locale: string): string {
    return this.i18n.t(`language.${locale}`);
  }

  onConversationSelected(id: number): void {
    if (this.isMobileView()) {
      this.sidebarOpen.set(false);
    }
    this.router.navigate(['/chat', id]);
  }

  onLogout(): void {
    this.authService.logout().subscribe({
      next: () => this.router.navigate(['/login']),
      error: () => this.router.navigate(['/login'])
    });
  }

  private checkViewport(): void {
    const mobile = window.innerWidth < 768;
    this.isMobileView.set(mobile);
    this.sidebarOpen.set(!mobile);
  }
}
