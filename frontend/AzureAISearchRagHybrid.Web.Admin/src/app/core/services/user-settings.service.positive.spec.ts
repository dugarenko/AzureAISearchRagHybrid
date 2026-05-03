import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { UserSettingsService } from './user-settings.service';
import { UserSettings } from '../models/user-settings.model';
import { environment } from '../../../environments/environment';

const settingsUrl = `${environment.apiBaseUrl}/api/v1/user/settings`;

const mockSettings: UserSettings = {
  id: 1, userId: 1,
  defaultConversationTitle: null, maxMessagesInView: 50
};

describe('UserSettingsService - positive', () => {
  let service: UserSettingsService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service  = TestBed.inject(UserSettingsService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('should have null currentSettings initially', () => {
    expect(service.currentSettings()).toBeNull();
  });

  describe('load()', () => {
    it('should GET from user settings URL', () => {
      service.load().subscribe();
      const req = httpMock.expectOne(settingsUrl);
      expect(req.request.method).toBe('GET');
      req.flush(mockSettings);
    });

    it('should set currentSettings signal after load', () => {
      service.load().subscribe();
      httpMock.expectOne(settingsUrl).flush(mockSettings);
      expect(service.currentSettings()).toEqual(mockSettings);
    });

    it('should return cached settings on second call (no new request)', () => {
      service.load().subscribe();
      httpMock.expectOne(settingsUrl).flush(mockSettings);

      service.load().subscribe();
      expect(httpMock.match(settingsUrl).length).toBe(0);
    });

    it('should return cached value synchronously on second call', () => {
      service.load().subscribe();
      httpMock.expectOne(settingsUrl).flush(mockSettings);

      let result: UserSettings | undefined;
      service.load().subscribe(s => (result = s));
      expect(result).toEqual(mockSettings);
    });
  });

  describe('update() – without cached settings', () => {
    it('should first GET then PUT', () => {
      service.update({ maxMessagesInView: 100 });

      const getReq = httpMock.expectOne(settingsUrl);
      expect(getReq.request.method).toBe('GET');
      getReq.flush(mockSettings);

      const putReq = httpMock.expectOne(settingsUrl);
      expect(putReq.request.method).toBe('PUT');
      putReq.flush({ ...mockSettings, maxMessagesInView: 100 });
    });

    it('should merge partial with loaded settings in PUT body', () => {
      service.update({ maxMessagesInView: 99 });

      httpMock.expectOne(req => req.method === 'GET').flush(mockSettings);

      const putReq = httpMock.expectOne(req => req.method === 'PUT');
      expect(putReq.request.body).toEqual({ ...mockSettings, maxMessagesInView: 99 });
      putReq.flush({ ...mockSettings, maxMessagesInView: 99 });
    });
  });

  describe('update() – with cached settings', () => {
    beforeEach(() => {
      service.load().subscribe();
      httpMock.expectOne(settingsUrl).flush(mockSettings);
    });

    it('should PUT immediately without a GET', () => {
      service.update({ maxMessagesInView: 200 });
      const req = httpMock.expectOne(settingsUrl);
      expect(req.request.method).toBe('PUT');
      req.flush({ ...mockSettings, maxMessagesInView: 200 });
    });

    it('should update currentSettings after PUT response', () => {
      service.update({ maxMessagesInView: 77 });
      httpMock.expectOne(settingsUrl).flush({ ...mockSettings, maxMessagesInView: 77 });
      expect(service.currentSettings()?.maxMessagesInView).toBe(77);
    });

    it('should merge partial with cached settings in PUT body', () => {
      service.update({ maxMessagesInView: 150 });
      const req = httpMock.expectOne(settingsUrl);
      expect(req.request.body.defaultConversationTitle).toBeNull();
      expect(req.request.body.maxMessagesInView).toBe(150);
      req.flush({ ...mockSettings, maxMessagesInView: 150 });
    });
  });
});
