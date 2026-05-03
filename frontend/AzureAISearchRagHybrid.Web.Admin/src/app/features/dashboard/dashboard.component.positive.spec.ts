import { TestBed, ComponentFixture } from '@angular/core/testing';
import { of } from 'rxjs';
import { provideRouter } from '@angular/router';
import { Router } from '@angular/router';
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

describe('DashboardComponent - positive', () => {
  let component: DashboardComponent;
  let fixture: ComponentFixture<DashboardComponent>;
  let diagnosticsSpy: jasmine.SpyObj<DiagnosticsService>;
  let importJobSpy: jasmine.SpyObj<ImportJobService>;
  let incidentSpy: jasmine.SpyObj<SecurityIncidentService>;
  let router: Router;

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
    router    = TestBed.inject(Router);
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  describe('ngOnInit()', () => {
    it('should call getDiagnostics on init', () => {
      expect(diagnosticsSpy.getDiagnostics).toHaveBeenCalled();
    });

    it('should call getImportJobs with page:1, pageSize:5 on init', () => {
      expect(importJobSpy.getImportJobs).toHaveBeenCalledWith({ page: 1, pageSize: 5 });
    });
  });

  describe('loadDiagnostics()', () => {
    it('should set diagnostics signal on success', () => {
      expect(component.diagnostics()).toEqual(mockDiagnostics);
    });

    it('should clear isLoadingDiagnostics after success', () => {
      expect(component.isLoadingDiagnostics()).toBeFalse();
    });
  });

  describe('loadRecentJobs()', () => {
    it('should set recentJobs signal on success', () => {
      expect(component.recentJobs().length).toBe(1);
      expect(component.recentJobs()[0].dataSourceName).toBe('DS1');
    });

    it('should clear isLoadingJobs after success', () => {
      expect(component.isLoadingJobs()).toBeFalse();
    });
  });

  describe('runDiagnostics()', () => {
    it('should call testConnections', () => {
      component.runDiagnostics();
      expect(diagnosticsSpy.testConnections).toHaveBeenCalled();
    });

    it('should update diagnostics signal with result', () => {
      const newResult = { ...mockDiagnostics, isHealthy: false };
      diagnosticsSpy.testConnections.and.returnValue(of(newResult));
      component.runDiagnostics();
      expect(component.diagnostics()?.isHealthy).toBeFalse();
    });

    it('should clear isRunningTest after success', () => {
      component.runDiagnostics();
      expect(component.isRunningTest()).toBeFalse();
    });
  });

  describe('getComponentIcon()', () => {
    it('should return "check_circle" for healthy component', () => {
      expect(component.getComponentIcon({ name: 'DB', isHealthy: true, responseTimeMs: 5 })).toBe('check_circle');
    });
  });

  describe('healthyComponentsCount', () => {
    it('should count only healthy components', () => {
      expect(component.healthyComponentsCount).toBe(1);
    });
  });

  describe('getSystemStatusLabel()', () => {
    it('should return ok label when system is healthy', () => {
      component.diagnostics.set({ ...mockDiagnostics, isHealthy: true });
      expect(component.getSystemStatusLabel()).toBe('dashboard.statusValue.ok');
    });
  });

  describe('getLastImportStatusLabel()', () => {
    it('should return status label of the first job', () => {
      const label = component.getLastImportStatusLabel();
      expect(label).toBe('importStatus.completed');
    });
  });

  describe('getBannerTitle()', () => {
    it('should return healthy banner when true', () => {
      expect(component.getBannerTitle(true)).toBe('dashboard.banner.healthy');
    });
  });

  describe('getConnectedComponentsLabel()', () => {
    it('should include component count', () => {
      const label = component.getConnectedComponentsLabel();
      expect(label).toContain('2');
    });
  });

  describe('getHealthyComponentsLabel()', () => {
    it('should include healthy count', () => {
      const label = component.getHealthyComponentsLabel();
      expect(label).toContain('1');
    });
  });

  describe('navigateTo()', () => {
    it('should navigate to the given path', () => {
      const navSpy = spyOn(router, 'navigate');
      component.navigateTo('/data-sources');
      expect(navSpy).toHaveBeenCalledWith(['/data-sources']);
    });
  });

  describe('getJobStatusLabel()', () => {
    it('should return i18n key for job status', () => {
      expect(component.getJobStatusLabel(mockJob)).toBe('importStatus.completed');
    });
  });

  describe('getJobStatusCss()', () => {
    it('should return CSS class for job status', () => {
      expect(component.getJobStatusCss(mockJob)).toBe('status-completed');
    });
  });
});
