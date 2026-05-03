import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';
import { DiagnosticsService } from '../../core/services/diagnostics.service';
import { DiagnosticsResult, ComponentHealth } from '../../core/models/diagnostics.model';
import { AdminI18nService } from '../../core/i18n/admin-i18n.service';
import { resolveDiagnosticsComponentNameKey } from '../../core/i18n/diagnostics-component-names';

@Component({
  selector: 'app-diagnostics',
  standalone: true,
  imports: [
    DatePipe,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatDividerModule,
    MatTooltipModule
  ],
  templateUrl: './diagnostics.component.html',
  styleUrl: './diagnostics.component.scss'
})
export class DiagnosticsComponent implements OnInit {
  private readonly diagnosticsService = inject(DiagnosticsService);
  readonly i18n = inject(AdminI18nService);

  readonly diagnostics = signal<DiagnosticsResult | null>(null);
  readonly isLoading = signal(false);
  readonly isTesting = signal(false);

  ngOnInit(): void {
    this.loadDiagnostics();
  }

  loadDiagnostics(): void {
    this.isLoading.set(true);
    this.diagnosticsService.getDiagnostics().subscribe({
      next: result => {
        this.diagnostics.set(result);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  runTest(): void {
    this.isTesting.set(true);
    this.diagnosticsService.testConnections().subscribe({
      next: result => {
        this.diagnostics.set(result);
        this.isTesting.set(false);
      },
      error: () => this.isTesting.set(false)
    });
  }

  getComponentIcon(component: ComponentHealth): string {
    return component.isHealthy ? 'check_circle' : 'error';
  }

  getComponentDisplayName(componentName: string): string {
    const key = resolveDiagnosticsComponentNameKey(componentName);
    return key ? this.i18n.t(key) : componentName;
  }

  getBannerTitle(isHealthy: boolean): string {
    return isHealthy
      ? this.i18n.t('diagnostics.banner.healthy')
      : this.i18n.t('diagnostics.banner.unhealthy');
  }

  get healthyCount(): number {
    return this.diagnostics()?.components.filter(c => c.isHealthy).length ?? 0;
  }

  get totalCount(): number {
    return this.diagnostics()?.components.length ?? 0;
  }

  getHealthySummary(): string {
    return this.i18n.t('diagnostics.banner.summary', {
      healthy: this.healthyCount,
      total: this.totalCount
    });
  }
}
