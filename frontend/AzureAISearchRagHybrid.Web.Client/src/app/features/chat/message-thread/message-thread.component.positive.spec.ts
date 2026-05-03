import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of } from 'rxjs';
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

describe('MessageThreadComponent - positive', () => {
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

  it('should create', () => {
    fixture.detectChanges();
    expect(component).toBeTruthy();
  });

  describe('ngOnInit()', () => {
    it('should load messages when id is provided', () => {
      component.id = '1';
      fixture.detectChanges();
      expect(conversationServiceMock.getConversation).toHaveBeenCalledWith(1);
      expect(component.messages().length).toBe(2);
    });
  });

  describe('ngOnChanges()', () => {
    it('should reload messages when id input changes after init', () => {
      component.id = '1';
      fixture.detectChanges();
      conversationServiceMock.getConversation.calls.reset();

      component.ngOnChanges({
        id: { currentValue: '2', previousValue: '1', firstChange: false, isFirstChange: () => false }
      });

      expect(conversationServiceMock.getConversation).toHaveBeenCalledWith(2);
    });
  });

  describe('onSendMessage()', () => {
    beforeEach(() => {
      component.id = '1';
      fixture.detectChanges();
      component.messages.set([]);
    });

    it('should add a temporary user message immediately (optimistic update)', () => {
      chatServiceMock.sendMessage.and.returnValue(of(mockSendResponse));
      component.onSendMessage('Moje pytanie');
      const msgs = component.messages();
      expect(msgs.length).toBeGreaterThanOrEqual(1);
      expect(msgs[0].content).toBe('Moje pytanie');
      expect(msgs[0].role).toBe(MessageRole.User);
    });

    it('should replace the temp message ID with the server-assigned userMessageId on success', () => {
      chatServiceMock.sendMessage.and.returnValue(of(mockSendResponse));
      component.onSendMessage('Moje pytanie');
      const msgs = component.messages();
      const userMsg = msgs.find(m => m.role === MessageRole.User);
      expect(userMsg?.id).toBe(mockSendResponse.userMessageId);
    });

    it('should append the assistant reply after the user message on success', () => {
      chatServiceMock.sendMessage.and.returnValue(of(mockSendResponse));
      component.onSendMessage('Moje pytanie');
      const msgs = component.messages();
      expect(msgs.length).toBe(2);
      const assistantMsg = msgs.find(m => m.role === MessageRole.Assistant);
      expect(assistantMsg?.content).toBe('Odpowiedz AI');
      expect(assistantMsg?.id).toBe(mockSendResponse.assistantMessageId);
    });

    it('should set isSending to false after success', () => {
      chatServiceMock.sendMessage.and.returnValue(of(mockSendResponse));
      component.onSendMessage('Pytanie');
      expect(component.isSending()).toBeFalse();
    });
  });

  describe('loadMessages()', () => {
    it('should replace previous messages with the newly loaded ones', () => {
      const oldMsg = makeMessage(1, MessageRole.User, 'stara wiadomosc');
      component.messages.set([oldMsg]);
      const newMessages = [makeMessage(20, MessageRole.User, 'nowa')];
      conversationServiceMock.getConversation.and.returnValue(of({ ...mockConversationDetail, messages: newMessages }));

      component.loadMessages(2);

      expect(component.messages().length).toBe(1);
      expect(component.messages()[0].id).toBe(20);
    });

    it('should set isLoading to false after success', () => {
      component.loadMessages(1);
      expect(component.isLoading()).toBeFalse();
    });
  });
});
