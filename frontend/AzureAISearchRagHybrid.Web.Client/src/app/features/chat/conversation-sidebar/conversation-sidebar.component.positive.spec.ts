import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of } from 'rxjs';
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

describe('ConversationSidebarComponent - positive', () => {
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

  it('should create', () => {
    fixture.detectChanges();
    expect(component).toBeTruthy();
  });

  describe('ngOnInit()', () => {
    it('should load conversations on init', () => {
      const convs = [makeConversation(1, 'Test')];
      conversationServiceMock.getConversations.and.returnValue(of(pagedResult(convs)));
      fixture.detectChanges();
      expect(component.conversations().length).toBe(1);
      expect(component.conversations()[0].title).toBe('Test');
    });

    it('should set isLoading to false after load', () => {
      fixture.detectChanges();
      expect(component.isLoading()).toBeFalse();
    });
  });

  describe('onCancelEdit()', () => {
    it('should clear editingId', () => {
      component.editingId.set(5);
      component.onCancelEdit();
      expect(component.editingId()).toBeNull();
    });
  });

  describe('onEditBlur()', () => {
    it('should call onConfirmEdit when not cancelled', () => {
      fixture.detectChanges();
      const conv = makeConversation(1, 'Stary tytul');
      component.conversations.set([conv]);
      component.editingId.set(1);
      component.editingTitle.set('Nowy tytul');
      conversationServiceMock.updateConversationTitle.and.returnValue(of({ ...conv, title: 'Nowy tytul' }));

      component.onEditBlur(1);

      expect(conversationServiceMock.updateConversationTitle).toHaveBeenCalledWith(1, 'Nowy tytul');
    });
  });

  describe('onConfirmEdit()', () => {
    it('should update title in the list on success', () => {
      fixture.detectChanges();
      component.conversations.set([makeConversation(1, 'Stary')]);
      component.editingId.set(1);
      component.editingTitle.set('Nowy');
      conversationServiceMock.updateConversationTitle.and.returnValue(of(makeConversation(1, 'Nowy')));

      component.onConfirmEdit(1);

      expect(component.conversations()[0].title).toBe('Nowy');
    });
  });

  describe('onDeleteConversation()', () => {
    const event = { stopPropagation: jasmine.createSpy() } as unknown as MouseEvent;

    beforeEach(() => {
      fixture.detectChanges();
      component.conversations.set([makeConversation(1, 'A'), makeConversation(2, 'B')]);
    });

    it('should remove conversation from list on success', () => {
      conversationServiceMock.deleteConversation.and.returnValue(of(null));
      component.onDeleteConversation(1, event);
      expect(component.conversations().map(c => c.id)).toEqual([2]);
    });

    it('should navigate away when the deleted conversation is selected', () => {
      conversationServiceMock.deleteConversation.and.returnValue(of(null));
      component.selectedId.set(1);
      component.onDeleteConversation(1, event);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/chat']);
      expect(component.selectedId()).toBeNull();
    });
  });
});
