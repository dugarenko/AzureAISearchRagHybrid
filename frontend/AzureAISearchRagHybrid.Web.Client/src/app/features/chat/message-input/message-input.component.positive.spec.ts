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

describe('MessageInputComponent - positive', () => {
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

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  describe('@Input() disabled', () => {
    it('should disable messageControl when set to true', () => {
      component.disabled = true;
      expect(component.messageControl.disabled).toBeTrue();
    });

    it('should enable messageControl when set to false', () => {
      component.disabled = true;
      component.disabled = false;
      expect(component.messageControl.enabled).toBeTrue();
    });
  });

  describe('charCount', () => {
    it('should be 0 when input is empty', () => {
      expect(component.charCount()).toBe(0);
    });

    it('should reflect current character count after setValue', () => {
      component.messageControl.setValue('witaj');
      expect(component.charCount()).toBe(5);
    });

    it('should update charCount when value changes', () => {
      component.messageControl.setValue('abc');
      expect(component.charCount()).toBe(3);
      component.messageControl.setValue('abcdef');
      expect(component.charCount()).toBe(6);
    });

    it('should return 0 after clearing the input', () => {
      component.messageControl.setValue('tekst');
      component.messageControl.setValue('');
      expect(component.charCount()).toBe(0);
    });
  });

  describe('onSubmit()', () => {
    it('should emit messageSent with trimmed text', () => {
      const spy = spyOn(component.messageSent, 'emit');
      component.messageControl.setValue('  witaj swiecie  ');
      component.onSubmit();
      expect(spy).toHaveBeenCalledWith('witaj swiecie');
    });

    it('should clear the input after emit', () => {
      component.messageControl.setValue('test');
      component.onSubmit();
      expect(component.messageControl.value).toBe('');
    });
  });

  describe('onKeyDown()', () => {
    it('should call onSubmit and preventDefault on Enter (without Shift)', () => {
      const submitSpy = spyOn(component, 'onSubmit');
      const event = new KeyboardEvent('keydown', { key: 'Enter', shiftKey: false });
      spyOn(event, 'preventDefault');
      component.onKeyDown(event);
      expect(event.preventDefault).toHaveBeenCalled();
      expect(submitSpy).toHaveBeenCalled();
    });
  });
});
