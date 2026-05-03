import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { DatePipe } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { FormsModule } from '@angular/forms';
import { DiagnosticsService } from '../../core/services/diagnostics.service';
import { ImportJobService } from '../../core/services/import-job.service';
import { SecurityIncidentService } from '../../core/services/security-incident.service';
import { DiagnosticsResult, ComponentHealth } from '../../core/models/diagnostics.model';
import {
  ImportJob,
  ImportJobStatus,
  IMPORT_JOB_STATUS_LABEL_KEYS,
  IMPORT_JOB_STATUS_CSS
} from '../../core/models/import-job.model';
import { SecurityIncident } from '../../core/models/security-incident.model';
import { AdminI18nService } from '../../core/i18n/admin-i18n.service';
import { resolveDiagnosticsComponentNameKey } from '../../core/i18n/diagnostics-component-names';
import { ResolveIncidentDialogComponent } from './resolve-incident-dialog.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    DatePipe,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatProgressBarModule,
    MatTooltipModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSnackBarModule
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private readonly diagnosticsService = inject(DiagnosticsService);
  private readonly importJobService = inject(ImportJobService);
  private readonly incidentService = inject(SecurityIncidentService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  private readonly router = inject(Router);
  readonly i18n = inject(AdminI18nService);

  readonly diagnostics = signal<DiagnosticsResult | null>(null);
  readonly recentJobs = signal<ImportJob[]>([]);
  readonly incidents = signal<SecurityIncident[]>([]);
  readonly isLoadingDiagnostics = signal(false);
  readonly isLoadingJobs = signal(false);
  readonly isLoadingIncidents = signal(false);
  readonly isRunningTest = signal(false);

  readonly jobColumns = ['dataSourceName', 'status', 'progress', 'createdAt'];
  readonly IMPORT_JOB_STATUS_CSS = IMPORT_JOB_STATUS_CSS;

  ngOnInit(): void {
    this.loadDiagnostics();
    this.loadRecentJobs();
    this.loadIncidents();
  }

  loadDiagnostics(): void {
    this.isLoadingDiagnostics.set(true);
    this.diagnosticsService.getDiagnostics().subscribe({
      next: result => {
        this.diagnostics.set(result);
        this.isLoadingDiagnostics.set(false);
      },
      error: () => this.isLoadingDiagnostics.set(false)
    });
  }

  loadRecentJobs(): void {
    this.isLoadingJobs.set(true);
    this.importJobService.getImportJobs({ page: 1, pageSize: 5 }).subscribe({
      next: result => {
        this.recentJobs.set(result.items);
        this.isLoadingJobs.set(false);
      },
      error: () => this.isLoadingJobs.set(false)
    });
  }

  loadIncidents(): void {
    this.isLoadingIncidents.set(true);
    this.incidentService.getIncidents().subscribe({
      next: result => {
        this.incidents.set(result);
        this.isLoadingIncidents.set(false);
      },
      error: () => this.isLoadingIncidents.set(false)
    });
  }

  acknowledgeIncident(incident: SecurityIncident): void {
    this.incidentService.acknowledge(incident.id).subscribe({
      next: () => {
        this.incidents.update(list =>
          list.map(i => i.id === incident.id ? { ...i, status: 'Acknowledged' as const } : i)
        );
      },
      error: () => {
        this.snackBar.open(this.i18n.t('incidents.messages.acknowledgeFailed'), '', { duration: 3000 });
      }
    });
  }

  openResolveDialog(incident: SecurityIncident): void {
    const dialogRef = this.dialog.open(ResolveIncidentDialogComponent, {
      width: '480px',
      data: { incidentId: incident.id, userEmail: incident.userEmail }
    });

    dialogRef.afterClosed().subscribe((note: string | undefined) => {
      if (note === undefined) return; // anulowano
      this.incidentService.resolve(incident.id, { resolutionNote: note || undefined }).subscribe({
        next: () => {
          this.incidents.update(list => list.filter(i => i.id !== incident.id));
          this.snackBar.open(this.i18n.t('incidents.messages.resolved'), '', { duration: 3000 });
        },
        error: () => {
          this.snackBar.open(this.i18n.t('incidents.messages.resolveFailed'), '', { duration: 3000 });
        }
      });
    });
  }

  getIncidentStatusCss(incident: SecurityIncident): string {
    return incident.status === 'Active' ? 'chip-red' : 'chip-orange';
  }

  runDiagnostics(): void {
    this.isRunningTest.set(true);
    this.diagnosticsService.testConnections().subscribe({
      next: result => {
        this.diagnostics.set(result);
        this.isRunningTest.set(false);
      },
      error: () => this.isRunningTest.set(false)
    });
  }

  getComponentIcon(component: ComponentHealth): string {
    return component.isHealthy ? 'check_circle' : 'error';
  }

  getComponentDisplayName(componentName: string): string {
    const key = resolveDiagnosticsComponentNameKey(componentName);
    return key ? this.i18n.t(key) : componentName;
  }

  get healthyComponentsCount(): number {
    return (this.diagnostics()?.components ?? []).filter(c => c.isHealthy).length;
  }

  getJobStatusLabel(job: ImportJob): string {
    return this.i18n.t(IMPORT_JOB_STATUS_LABEL_KEYS[job.status]);
  }

  getJobStatusCss(job: ImportJob): string {
    return IMPORT_JOB_STATUS_CSS[job.status];
  }

  getSystemStatusLabel(): string {
    return this.diagnostics()?.isHealthy
      ? this.i18n.t('dashboard.statusValue.ok')
      : this.i18n.t('dashboard.statusValue.issues');
  }

  getLastImportStatusLabel(): string {
    const recent = this.recentJobs()[0];
    if (!recent) {
      return this.i18n.t('dashboard.lastImport.none');
    }

    return this.getJobStatusLabel(recent);
  }

  getBannerTitle(isHealthy: boolean): string {
    return isHealthy
      ? this.i18n.t('dashboard.banner.healthy')
      : this.i18n.t('dashboard.banner.unhealthy');
  }

  getConnectedComponentsLabel(): string {
    return this.i18n.t('dashboard.components.checked', {
      count: this.diagnostics()?.components?.length ?? 0
    });
  }

  getHealthyComponentsLabel(): string {
    return this.i18n.t('dashboard.components.healthy', {
      count: this.healthyComponentsCount
    });
  }

  navigateTo(path: string): void {
    this.router.navigate([path]);
  }
}
