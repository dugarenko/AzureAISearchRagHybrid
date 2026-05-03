import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatCardModule } from '@angular/material/card';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog } from '@angular/material/dialog';

import { UserService } from '../../../core/services/user.service';
import { UserSummary, UserStatus, getUserStatus, USER_STATUS_CSS } from '../../../core/models/user.model';
import { AdminI18nService } from '../../../core/i18n/admin-i18n.service';
import { AdminTranslationKey } from '../../../core/i18n/admin-translations';
import { ConfirmDialogComponent } from '../../../shared/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-users-list',
  standalone: true,
  imports: [
    DatePipe,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatChipsModule,
    MatCardModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    MatTooltipModule
  ],
  templateUrl: './users-list.component.html',
  styleUrl: './users-list.component.scss'
})
export class UsersListComponent implements OnInit {
  private readonly userService = inject(UserService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);
  readonly i18n = inject(AdminI18nService);

  readonly users = signal<UserSummary[]>([]);
  readonly totalCount = signal(0);
  readonly isLoading = signal(false);
  readonly pageIndex = signal(0);
  readonly pageSize = signal(10);

  readonly displayedColumns = ['name', 'email', 'roles', 'status', 'createdAt', 'actions'];
  readonly USER_STATUS_CSS = USER_STATUS_CSS;

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.isLoading.set(true);
    this.userService.getUsers({
      page: this.pageIndex() + 1,
      pageSize: this.pageSize(),
      includeInactive: true
    }).subscribe({
      next: result => {
        this.users.set(result.items);
        this.totalCount.set(result.totalCount);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.snackBar.open(this.i18n.t('users.messages.loadFailed'), this.i18n.t('common.close'), {
          duration: 4000,
          panelClass: ['snackbar-error']
        });
      }
    });
  }

  getStatus(user: UserSummary): UserStatus {
    return getUserStatus(user);
  }

  getStatusLabelKey(user: UserSummary): AdminTranslationKey {
    const status = getUserStatus(user);
    const map: Record<UserStatus, AdminTranslationKey> = {
      active: 'users.status.active',
      blocked: 'users.status.blocked',
      inactive: 'users.status.inactive'
    };
    return map[status];
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.loadUsers();
  }

  blockUser(user: UserSummary): void {
    const fullName = `${user.firstName} ${user.lastName}`.trim() || user.email;
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: this.i18n.t('users.block.title'),
        message: this.i18n.t('users.block.message', { name: fullName }),
        confirmLabel: this.i18n.t('users.actions.block'),
        confirmColor: 'warn'
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.userService.blockUser(user.id).subscribe({
        next: () => {
          this.snackBar.open(
            this.i18n.t('users.messages.blocked', { name: fullName }),
            this.i18n.t('common.close'),
            { duration: 4000 }
          );
          this.loadUsers();
        },
        error: () => {
          this.snackBar.open(this.i18n.t('users.messages.blockFailed'), this.i18n.t('common.close'), {
            duration: 4000,
            panelClass: ['snackbar-error']
          });
        }
      });
    });
  }

  unblockUser(user: UserSummary): void {
    const fullName = `${user.firstName} ${user.lastName}`.trim() || user.email;
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: this.i18n.t('users.unblock.title'),
        message: this.i18n.t('users.unblock.message', { name: fullName }),
        confirmLabel: this.i18n.t('users.actions.unblock'),
        confirmColor: 'primary'
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (!confirmed) return;
      this.userService.unblockUser(user.id).subscribe({
        next: () => {
          this.snackBar.open(
            this.i18n.t('users.messages.unblocked', { name: fullName }),
            this.i18n.t('common.close'),
            { duration: 4000 }
          );
          this.loadUsers();
        },
        error: () => {
          this.snackBar.open(this.i18n.t('users.messages.unblockFailed'), this.i18n.t('common.close'), {
            duration: 4000,
            panelClass: ['snackbar-error']
          });
        }
      });
    });
  }
}
