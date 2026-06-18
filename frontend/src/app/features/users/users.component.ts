import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../core/services/api.service';
import { UserResponse } from '../../core/models/uims.models';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule, MatButtonModule, MatIconModule],
  template: `
    <div class="users-viewport" style="padding: 8px; display: flex; flex-direction: column; gap: 20px;">
      <div class="header-section">
        <h2 class="title-gradient" style="font-size: 26px; margin-bottom: 4px;">User Registry (RBAC)</h2>
        <p class="subtitle" style="font-size: 13px; color: var(--text-secondary);">Manage faculty, student, admin, and manager system login accounts</p>
      </div>

      <div class="table-container glass-panel" style="padding: 20px;">
        <table style="width: 100%; border-collapse: collapse;">
          <thead>
            <tr style="border-bottom: 1px solid var(--border-color); text-align: left; font-size: 12px; font-weight: 600; color: var(--text-secondary); text-transform: uppercase;">
              <th style="padding: 10px 12px;">Employee ID</th>
              <th style="padding: 10px 12px;">Full Name</th>
              <th style="padding: 10px 12px;">Email</th>
              <th style="padding: 10px 12px;">Phone</th>
              <th style="padding: 10px 12px;">Role</th>
              <th style="padding: 10px 12px;">Department</th>
              <th style="padding: 10px 12px;">Status</th>
            </tr>
          </thead>
          <tbody>
            @for (u of users(); track u.id) {
              <tr style="border-bottom: 1px solid var(--border-color); font-size: 13px;">
                <td style="padding: 12px;">{{ u.employeeId }}</td>
                <td style="padding: 12px;">{{ u.fullName }}</td>
                <td style="padding: 12px;">{{ u.email }}</td>
                <td style="padding: 12px;">{{ u.phone }}</td>
                <td style="padding: 12px;"><span style="background: rgba(6, 182, 212, 0.1); color: var(--color-primary); padding: 2px 8px; border-radius: 12px; font-size: 11px; font-weight: 600;">{{ u.role }}</span></td>
                <td style="padding: 12px;">{{ u.departmentName || 'N/A' }}</td>
                <td style="padding: 12px;"><span style="color: var(--color-success); font-weight: 600;">✓ Active</span></td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `
})
export class UsersComponent implements OnInit {
  public users = signal<UserResponse[]>([]);

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.apiService.get<{ items: UserResponse[] }>('users').subscribe(res => {
      this.users.set(res.items);
    });
  }
}
