import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of, throwError } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { MessageThreadComponent } from './message-thread.component';
import { ConversationService } from '../../../core/services/conversation.service';
import { ChatService, SendMessageResponse } from '../../../core/services/chat.service';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';
import { MessageRole } from '../../../core/models/message.model';

const makeMessage = (id: number, role: MessageRole, content: string) => ({
  id,
  conversationId: 1,
  role,
  content,
  createdAt: '2024-01-01T00:00:00Z'
});

const mockConversationDetail = {
  id: 1,
  title: 'Test',
  createdAt: '2024-01-01T00:00:00Z',
  messages: [makeMessage(10, MessageRole.User, 'Pytanie'), makeMessage(11, MessageRole.Assistant, 'Odpowiedz')]
};

const mockSendResponse: SendMessageResponse = {
  userMessageId: 99,
  assistantMessageId: 100,
  answer: 'Odpowiedz AI',
  sources: [],
  tokensUsed: 50,
  processingTimeMs: 200
};

const conversationServiceMock = {
  getConversation: jasmine.createSpy('getConversation').and.returnValue(of(mockConversationDetail)),
  getConversations: jasmine.createSpy(),
  createConversation: jasmine.createSpy(),
  deleteConversation: jasmine.createSpy(),
  updateConversationTitle: jasmine.createSpy()
};

const chatServiceMock = {
  sendMessage: jasmine.createSpy('sendMessage').and.returnValue(of(mockSendResponse))
};

const i18nMock = {
  t: (key: string) => key,
  setLocale: jasmine.createSpy(),
  supportedLocales: signal(['pl', 'en', 'de'] as readonly string[]),
  currentLocale: signal<'pl' | 'en' | 'de'>('pl'),
  loadSupportedLocales: () => of([]),
  initialize: () => {}
};

describe('MessageThreadComponent - negative', () => {
  let component: MessageThreadComponent;
  let fixture: ComponentFixture<MessageThreadComponent>;

  beforeEach(async () => {
    conversationServiceMock.getConversation.calls.reset();
    chatServiceMock.sendMessage.calls.reset();
    conversationServiceMock.getConversation.and.returnValue(of(mockConversationDetail));
    chatServiceMock.sendMessage.and.returnValue(of(mockSendResponse));

    await TestBed.configureTestingModule({
      imports: [MessageThreadComponent],
      providers: [
        provideAnimationsAsync(),
        { provide: ConversationService, useValue: conversationServiceMock },
        { provide: ChatService, useValue: chatServiceMock },
        { provide: ClientI18nService, useValue: i18nMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(MessageThreadComponent);
    component = fixture.componentInstance;
  });

  describe('ngOnInit()', () => {
    it('should not call the API when id is undefined', () => {
      fixture.detectChanges();
      expect(conversationServiceMock.getConversation).not.toHaveBeenCalled();
      expect(component.messages()).toEqual([]);
    });
  });

  describe('ngOnChanges()', () => {
    it('should not reload on firstChange (handled by ngOnInit)', () => {
      component.ngOnChanges({
        id: { currentValue: '1', previousValue: undefined, firstChange: true, isFirstChange: () => true }
      });
      expect(conversationServiceMock.getConversation).not.toHaveBeenCalled();
    });
  });

  describe('onSendMessage()', () => {
    beforeEach(() => {
      component.id = '1';
      fixture.detectChanges();
      component.messages.set([]);
    });

    it('should roll back the optimistic user message on error', () => {
      const error = new HttpErrorResponse({ status: 500 });
      chatServiceMock.sendMessage.and.returnValue(throwError(() => error));
      component.onSendMessage('Pytanie z bledem');
      expect(component.messages()).toEqual([]);
    });

    it('should set isSending to false after error', () => {
      chatServiceMock.sendMessage.and.returnValue(throwError(() => new HttpErrorResponse({ status: 500 })));
      component.onSendMessage('Pytanie');
      expect(component.isSending()).toBeFalse();
    });

    it('should not send when id is undefined', () => {
      component.id = undefined;
      component.onSendMessage('Pytanie');
      expect(chatServiceMock.sendMessage).not.toHaveBeenCalled();
    });

    it('should not send when already sending', () => {
      component.isSending.set(true);
      component.onSendMessage('Pytanie');
      expect(chatServiceMock.sendMessage).not.toHaveBeenCalled();
    });
  });

  describe('loadMessages()', () => {
    it('should set isLoading to false after error', () => {
      conversationServiceMock.getConversation.and.returnValue(throwError(() => new Error()));
      component.loadMessages(1);
      expect(component.isLoading()).toBeFalse();
    });
  });
});
