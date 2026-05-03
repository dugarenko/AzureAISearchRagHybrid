import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { ConversationSidebarComponent } from './conversation-sidebar.component';
import { ConversationService } from '../../../core/services/conversation.service';
import { UserSettingsService } from '../../../core/services/user-settings.service';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';
import { DEFAULT_USER_SETTINGS } from '../../../core/models/user-settings.model';

const makeConversation = (id: number, title: string) => ({
  id,
  title,
  createdAt: '2024-01-01T00:00:00Z'
});

const pagedResult = (items: ReturnType<typeof makeConversation>[]) => ({
  items,
  totalCount: items.length,
  page: 1,
  pageSize: 20,
  totalPages: 1
});

const conversationServiceMock = {
  getConversations: jasmine.createSpy('getConversations').and.returnValue(of(pagedResult([]))),
  createConversation: jasmine.createSpy('createConversation'),
  deleteConversation: jasmine.createSpy('deleteConversation'),
  updateConversationTitle: jasmine.createSpy('updateConversationTitle'),
  getConversation: jasmine.createSpy()
};

const settingsMock = signal({ ...DEFAULT_USER_SETTINGS });

const userSettingsServiceMock = {
  settings: settingsMock,
  update: jasmine.createSpy('update'),
  saveSettings: jasmine.createSpy()
};

const i18nMock = {
  t: (key: string) => key,
  setLocale: jasmine.createSpy(),
  supportedLocales: signal(['pl', 'en', 'de'] as readonly string[]),
  currentLocale: signal<'pl' | 'en' | 'de'>('pl'),
  loadSupportedLocales: () => of([]),
  initialize: () => {}
};

const routerMock = { navigate: jasmine.createSpy('navigate') };

describe('ConversationSidebarComponent - negative', () => {
  let component: ConversationSidebarComponent;
  let fixture: ComponentFixture<ConversationSidebarComponent>;

  beforeEach(async () => {
    conversationServiceMock.getConversations.calls.reset();
    conversationServiceMock.createConversation.calls.reset();
    conversationServiceMock.deleteConversation.calls.reset();
    conversationServiceMock.updateConversationTitle.calls.reset();
    routerMock.navigate.calls.reset();
    settingsMock.set({ ...DEFAULT_USER_SETTINGS });

    conversationServiceMock.getConversations.and.returnValue(of(pagedResult([])));

    await TestBed.configureTestingModule({
      imports: [ConversationSidebarComponent],
      providers: [
        provideAnimationsAsync(),
        { provide: ConversationService, useValue: conversationServiceMock },
        { provide: UserSettingsService, useValue: userSettingsServiceMock },
        { provide: ClientI18nService, useValue: i18nMock },
        { provide: Router, useValue: routerMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ConversationSidebarComponent);
    component = fixture.componentInstance;
  });

  describe('ngOnInit()', () => {
    it('should set isLoading to false after load error', () => {
      conversationServiceMock.getConversations.and.returnValue(throwError(() => new Error()));
      fixture.detectChanges();
      expect(component.isLoading()).toBeFalse();
    });
  });

  describe('onCancelEdit()', () => {
    it('should set the internal _cancelledEdit flag so onEditBlur does not confirm', () => {
      fixture.detectChanges();
      component.editingId.set(1);
      component.editingTitle.set('Nowy tytul');
      conversationServiceMock.updateConversationTitle.and.returnValue(of(makeConversation(1, 'Nowy tytul')));

      component.onCancelEdit();
      component.onEditBlur(1);

      expect(conversationServiceMock.updateConversationTitle).not.toHaveBeenCalled();
    });
  });

  describe('onConfirmEdit()', () => {
    it('should not call API when title is unchanged', () => {
      fixture.detectChanges();
      component.conversations.set([makeConversation(3, 'Ten sam tytul')]);
      component.editingId.set(3);
      component.editingTitle.set('Ten sam tytul');

      component.onConfirmEdit(3);

      expect(conversationServiceMock.updateConversationTitle).not.toHaveBeenCalled();
    });

    it('should not call API when new title is empty', () => {
      fixture.detectChanges();
      component.conversations.set([makeConversation(3, 'Cos')]);
      component.editingId.set(3);
      component.editingTitle.set('   ');

      component.onConfirmEdit(3);

      expect(conversationServiceMock.updateConversationTitle).not.toHaveBeenCalled();
    });
  });

  describe('onDeleteConversation()', () => {
    const event = { stopPropagation: jasmine.createSpy() } as unknown as MouseEvent;

    beforeEach(() => {
      fixture.detectChanges();
      component.conversations.set([makeConversation(1, 'A'), makeConversation(2, 'B')]);
    });

    it('should also remove conversation on 404 (already deleted on server)', () => {
      conversationServiceMock.deleteConversation.and.returnValue(throwError(() => ({ status: 404 })));
      component.onDeleteConversation(1, event);
      expect(component.conversations().map(c => c.id)).toEqual([2]);
    });

    it('should keep conversation in list on non-404 error', () => {
      conversationServiceMock.deleteConversation.and.returnValue(throwError(() => ({ status: 500 })));
      component.onDeleteConversation(1, event);
      expect(component.conversations().length).toBe(2);
    });
  });
});
