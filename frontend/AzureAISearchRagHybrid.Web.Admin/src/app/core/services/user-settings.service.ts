import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { finalize, of, shareReplay, tap } from 'rxjs';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { UserSettings } from '../models/user-settings.model';

@Injectable({ providedIn: 'root' })
export class UserSettingsService {
  private readonly http = inject(HttpClient);
  private readonly settingsUrl = `${environment.apiBaseUrl}/api/v1/user/settings`;

  private readonly settings = signal<UserSettings | null>(null);
  private loadInFlight$: Observable<UserSettings> | null = null;

  readonly currentSettings = this.settings.asReadonly();

  load(): Observable<UserSettings> {
    const cached = this.settings();
    if (cached) {
      return of(cached);
    }

    if (this.loadInFlight$) {
      return this.loadInFlight$;
    }

    this.loadInFlight$ = this.http.get<UserSettings>(this.settingsUrl).pipe(
      tap(settings => this.settings.set(settings)),
      finalize(() => {
        this.loadInFlight$ = null;
      }),
      shareReplay(1)
    );

    return this.loadInFlight$;
  }

  update(partial: Partial<UserSettings>): void {
    const persist = (base: UserSettings): void => {
      const patch: UserSettings = {
        ...base,
        ...partial
      };

      this.http.put<UserSettings>(this.settingsUrl, patch).subscribe({
        next: saved => this.settings.set(saved),
        error: () => { /* silent fallback - UI state persists locally */ }
      });
    };

    const current = this.settings();
    if (current) {
      persist(current);
      return;
    }

    this.load().subscribe({
      next: loaded => persist(loaded),
      error: () => { /* silent fallback - API unavailable */ }
    });
  }
}
