import {
  Component,
  Input,
  Output,
  EventEmitter,
  ChangeDetectionStrategy,
  inject
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormControl } from '@angular/forms';

import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { TextFieldModule } from '@angular/cdk/text-field';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';

@Component({
    selector: 'app-message-input',
    changeDetection: ChangeDetectionStrategy.OnPush,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        MatFormFieldModule,
        MatInputModule,
        MatButtonModule,
        MatIconModule,
        MatTooltipModule,
        TextFieldModule
    ],
    templateUrl: './message-input.component.html',
    styleUrls: ['./message-input.component.scss']
})
export class MessageInputComponent {
  @Input()
  set disabled(value: boolean) {
    value ? this.messageControl.disable() : this.messageControl.enable();
  }

  @Output() messageSent = new EventEmitter<string>();
  readonly i18n = inject(ClientI18nService);

  readonly messageControl = new FormControl('');
  readonly maxLength = 4000;

  readonly charCount = toSignal(
    this.messageControl.valueChanges.pipe(map(v => v?.length ?? 0)),
    { initialValue: 0 }
  );

  onSubmit(): void {
    const value = this.messageControl.value?.trim();
    if (!value || this.messageControl.disabled) return;
    this.messageSent.emit(value);
    this.messageControl.setValue('');
  }

  onKeyDown(event: KeyboardEvent): void {
    if (event.key === 'Enter' && !event.shiftKey) {
      event.preventDefault();
      this.onSubmit();
    }
  }
}
