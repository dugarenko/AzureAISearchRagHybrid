import { Component, computed, inject, output } from '@angular/core';
import { RouterModule } from '@angular/router';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { AdminI18nService } from '../../core/i18n/admin-i18n.service';
import { AdminTranslationKey } from '../../core/i18n/admin-translations';

interface MenuItem {
  route: string;
  icon: string;
  labelKey: AdminTranslationKey;
}

interface RenderedMenuItem {
  route: string;
  icon: string;
  label: string;
}

@Component({
  selector: 'app-nav-menu',
  standalone: true,
  imports: [RouterModule, MatListModule, MatIconModule],
  templateUrl: './nav-menu.component.html',
  styleUrl: './nav-menu.component.scss'
})
export class NavMenuComponent {
  readonly i18n = inject(AdminI18nService);

  readonly menuItemClicked = output<void>();

  private readonly rawMenuItems: MenuItem[] = [
    { route: '/dashboard', icon: 'dashboard', labelKey: 'menu.dashboard' },
    { route: '/data-sources', icon: 'storage', labelKey: 'menu.dataSources' },
    { route: '/import-jobs', icon: 'sync', labelKey: 'menu.importJobs' },
    { route: '/rag-settings', icon: 'tune', labelKey: 'menu.ragSettings' },
    { route: '/ai-models', icon: 'psychology', labelKey: 'menu.aiModels' },
    { route: '/search-indexes', icon: 'manage_search', labelKey: 'menu.searchIndexes' },
    { route: '/prompt-templates', icon: 'chat_bubble_outline', labelKey: 'menu.promptTemplates' },
    { route: '/document-reviews', icon: 'rate_review', labelKey: 'menu.documentReviews' },
    { route: '/users', icon: 'people', labelKey: 'menu.users' },
    { route: '/diagnostics', icon: 'monitor_heart', labelKey: 'menu.diagnostics' },
    { route: '/app-settings', icon: 'settings', labelKey: 'menu.appSettings' }
  ];

  readonly menuItems = computed<RenderedMenuItem[]>(() =>
    this.rawMenuItems.map(item => ({
      route: item.route,
      icon: item.icon,
      label: this.i18n.t(item.labelKey)
    }))
  );

  onItemClick(): void {
    this.menuItemClicked.emit();
  }
}
