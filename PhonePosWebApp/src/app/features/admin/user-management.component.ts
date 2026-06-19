import { Component, OnInit, ChangeDetectorRef, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';

interface UserItem { id: string; username: string; role: string; }

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-management.component.html'
})
export class UserManagementComponent implements OnInit {
  users: UserItem[] = [];
  form = { id: '', username: '', password: '', role: 'Sale' };
  loading = false;
  saving = false;
  error = '';
  roles = ['Admin', 'Sale', 'Customer'];
  private platformId = inject(PLATFORM_ID);

  constructor(private api: ApiService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    if (isPlatformBrowser(this.platformId)) {
      this.load();
    }
  }

  load() {
    this.loading = true;
    this.error = '';
    this.cdr.detectChanges();
    this.api.getUsers().subscribe({
      next: (u: any[]) => { this.users = u || []; this.loading = false; this.cdr.detectChanges(); },
      error: (err) => { this.error = 'Failed to load users'; this.loading = false; this.cdr.detectChanges(); console.error(err); }
    });
  }

  edit(u: UserItem) { this.form = { id: u.id, username: u.username, password: '', role: u.role }; }

  clear() { this.form = { id: '', username: '', password: '', role: 'Sale' }; }

  save() {
    if (!this.form.username) return;
    this.saving = true;
    this.error = '';
    this.cdr.detectChanges();

    if (this.form.id) {
      this.api.updateUser(this.form.id, { username: this.form.username, role: this.form.role }).subscribe({
        next: () => { this.saving = false; this.load(); this.clear(); this.cdr.detectChanges(); },
        error: (err) => { this.saving = false; this.error = 'Failed to update user'; this.cdr.detectChanges(); console.error(err); }
      });
    } else {
      this.api.createUser({ username: this.form.username, password: this.form.password || 'ChangeMe123!', role: this.form.role }).subscribe({
        next: () => { this.saving = false; this.load(); this.clear(); this.cdr.detectChanges(); },
        error: (err) => { this.saving = false; this.error = 'Failed to create user'; this.cdr.detectChanges(); console.error(err); }
      });
    }
  }

  remove(id: string) {
    if (!confirm('Delete this user?')) return;
    this.api.deleteUser(id).subscribe({
      next: () => this.load(),
      error: () => { this.error = 'Failed to delete user'; this.cdr.detectChanges(); }
    });
  }
}