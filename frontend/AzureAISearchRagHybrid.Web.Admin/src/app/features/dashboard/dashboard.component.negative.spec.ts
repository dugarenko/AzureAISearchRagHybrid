import { TestBed, ComponentFixture } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { provideRouter } from '@angular/router';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { DashboardComponent } from './dashboard.component';
import { DiagnosticsService } from '../../core/services/diagnostics.service';
import { ImportJobService } from '../../core/services/import-job.service';
import { SecurityIncidentService } from '../../core/services/security-incident.service';
import { AdminI18nService } from '../../core/i18n/admin-i18n.service';
import { DiagnosticsResult } from '../../core/models/diagnostics.model';
import { ImportJobStatus } from '../../core/models/import-job.model';

const i18nMock = { t: (key: string, params?: any) => params ? `${key}:${JSON.stringify(params)}` : key };

const mockDiagnostics: DiagnosticsResult = {
  isHealthy: true,
  status: 'Healthy',
  components: [
    { name: 'Database', isHealthy: true,  responseTimeMs: 10 },
    { name: 'Search',   isHealthy: false, responseTimeMs: 0, errorMessage: 'Timeout' }
  ],
  checkedAt: '2024-01-01T00:00:00Z'
};

const mockJob = {
  id: 1, dataSourceId: 1, dataSourceName: 'DS1',
  status: ImportJobStatus.Completed,
  totalItems: 10, processedItems: 10, failedItems: 0, skippedItems: 0,
  progressPercent: 100, isCompleted: true,
  createdAt: '2024-01-01T00:00:00Z', items: []
};

describe('DashboardComponent - negative', () => {
  let component: DashboardComponent;
  let fixture: ComponentFixture<DashboardComponent>;
  let diagnosticsSpy: jasmine.SpyObj<DiagnosticsService>;
  let importJobSpy: jasmine.SpyObj<ImportJobService>;
  let incidentSpy: jasmine.SpyObj<SecurityIncidentService>;

  beforeEach(async () => {
    diagnosticsSpy = jasmine.createSpyObj('DiagnosticsService', ['getDiagnostics', 'testConnections']);
    importJobSpy   = jasmine.createSpyObj('ImportJobService',   ['getImportJobs']);
    incidentSpy    = jasmine.createSpyObj('SecurityIncidentService', ['getIncidents', 'acknowledge', 'resolve']);

    diagnosticsSpy.getDiagnostics.and.returnValue(of(mockDiagnostics));
    diagnosticsSpy.testConnections.and.returnValue(of(mockDiagnostics));
    importJobSpy.getImportJobs.and.returnValue(of({ items: [mockJob], totalCount: 1, page: 1, pageSize: 5, totalPages: 1 }));
    incidentSpy.getIncidents.and.returnValue(of([]));
    incidentSpy.acknowledge.and.returnValue(of(undefined));
    incidentSpy.resolve.and.returnValue(of(undefined));

    await TestBed.configureTestingModule({
      imports: [DashboardComponent],
      providers: [
        provideRouter([]),
        provideAnimationsAsync(),
        { provide: DiagnosticsService,      useValue: diagnosticsSpy },
        { provide: ImportJobService,        useValue: importJobSpy },
        { provide: SecurityIncidentService, useValue: incidentSpy },
        { provide: AdminI18nService,        useValue: i18nMock }
      ]
    }).compileComponents();

    fixture   = TestBed.createComponent(DashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  describe('loadDiagnostics()', () => {
    it('should clear isLoadingDiagnostics on error', () => {
      diagnosticsSpy.getDiagnostics.and.returnValue(throwError(() => new Error('API error')));
      component.loadDiagnostics();
      expect(component.isLoadingDiagnostics()).toBeFalse();
    });
  });

  describe('loadRecentJobs()', () => {
    it('should clear isLoadingJobs on error', () => {
      importJobSpy.getImportJobs.and.returnValue(throwError(() => new Error('API error')));
      component.loadRecentJobs();
      expect(component.isLoadingJobs()).toBeFalse();
    });
  });

  describe('runDiagnostics()', () => {
    it('should clear isRunningTest on error', () => {
      diagnosticsSpy.testConnections.and.returnValue(throwError(() => new Error('Error')));
      component.runDiagnostics();
      expect(component.isRunningTest()).toBeFalse();
    });
  });

  describe('getComponentIcon()', () => {
    it('should return "error" for unhealthy component', () => {
      expect(component.getComponentIcon({ name: 'DB', isHealthy: false, responseTimeMs: 0 })).toBe('error');
    });
  });

  describe('healthyComponentsCount', () => {
    it('should return 0 when no diagnostics loaded', () => {
      component.diagnostics.set(null);
      expect(component.healthyComponentsCount).toBe(0);
    });
  });

  describe('getSystemStatusLabel()', () => {
    it('should return issues label when system is unhealthy', () => {
      component.diagnostics.set({ ...mockDiagnostics, isHealthy: false });
      expect(component.getSystemStatusLabel()).toBe('dashboard.statusValue.issues');
    });
  });

  describe('getLastImportStatusLabel()', () => {
    it('should return "none" key when no jobs', () => {
      component.recentJobs.set([]);
      expect(component.getLastImportStatusLabel()).toBe('dashboard.lastImport.none');
    });
  });

  describe('getBannerTitle()', () => {
    it('should return unhealthy banner when false', () => {
      expect(component.getBannerTitle(false)).toBe('dashboard.banner.unhealthy');
    });
  });
});
