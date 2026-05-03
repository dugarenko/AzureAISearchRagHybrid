import {
  Component,
  Input,
  inject,
  ChangeDetectionStrategy
} from '@angular/core';
import { CommonModule } from '@angular/common';

import { MatExpansionModule } from '@angular/material/expansion';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';

import { MessageSource } from '../../../core/models/source.model';
import { ClientI18nService } from '../../../core/i18n/client-i18n.service';

@Component({
    selector: 'app-source-citations',
    changeDetection: ChangeDetectionStrategy.OnPush,
    imports: [
        CommonModule,
        MatExpansionModule,
        MatChipsModule,
        MatIconModule,
        MatCardModule
    ],
    templateUrl: './source-citations.component.html',
    styleUrls: ['./source-citations.component.scss']
})
export class SourceCitationsComponent {
  @Input() sources: MessageSource[] = [];
  readonly i18n = inject(ClientI18nService);

  formatScore(score: number): string {
    return `${Math.round(score * 100)}%`;
  }

  truncateExcerpt(excerpt: string | undefined, maxLength = 200): string {
    if (!excerpt) return '';
    return excerpt.length > maxLength
      ? excerpt.substring(0, maxLength) + '…'
      : excerpt;
  }
}
