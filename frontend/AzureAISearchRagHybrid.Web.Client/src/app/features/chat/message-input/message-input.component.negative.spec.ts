import { TestBed, ComponentFixture } from '@angular/core/testing';
import { signal } from '@angular/core';
import { of } from 'rxjs';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { MessageInputComponent } from './message-input.component';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';

const i18nMock = {
  t: (key: string) => key,
  setLocale: jasmine.createSpy('setLocale'),
  supportedLocales: signal(['pl', 'en', 'de'] as readonly string[]),
  currentLocale: signal<'pl' | 'en' | 'de'>('pl'),
  loadSupportedLocales: () => of([]),
  initialize: () => {}
};

describe('MessageInputComponent - negative', () => {
  let component: MessageInputComponent;
  let fixture: ComponentFixture<MessageInputComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MessageInputComponent],
      providers: [
        provideAnimationsAsync(),
        { provide: ClientI18nService, useValue: i18nMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(MessageInputComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  describe('onSubmit()', () => {
    it('should not emit when value is empty', () => {
      const spy = spyOn(component.messageSent, 'emit');
      component.messageControl.setValue('');
      component.onSubmit();
      expect(spy).not.toHaveBeenCalled();
    });

    it('should not emit when value is whitespace only', () => {
      const spy = spyOn(component.messageSent, 'emit');
      component.messageControl.setValue('   ');
      component.onSubmit();
      expect(spy).not.toHaveBeenCalled();
    });

    it('should not emit when control is disabled', () => {
      const spy = spyOn(component.messageSent, 'emit');
      component.messageControl.setValue('test');
      component.disabled = true;
      component.onSubmit();
      expect(spy).not.toHaveBeenCalled();
    });
  });

  describe('onKeyDown()', () => {
    it('should NOT call onSubmit on Shift+Enter', () => {
      const submitSpy = spyOn(component, 'onSubmit');
      const event = new KeyboardEvent('keydown', { key: 'Enter', shiftKey: true });
      component.onKeyDown(event);
      expect(submitSpy).not.toHaveBeenCalled();
    });

    it('should NOT call onSubmit on other keys', () => {
      const submitSpy = spyOn(component, 'onSubmit');
      component.onKeyDown(new KeyboardEvent('keydown', { key: 'a' }));
      component.onKeyDown(new KeyboardEvent('keydown', { key: 'Space' }));
      expect(submitSpy).not.toHaveBeenCalled();
    });
  });
});
