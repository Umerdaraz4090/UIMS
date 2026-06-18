import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../core/services/api.service';
import { DepartmentResponse } from '../../core/models/uims.models';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-departments',
  standalone: true,
  imports: [CommonModule, MatButtonModule, MatIconModule],
  template: `
    <div class="departments-viewport" style="padding: 8px; display: flex; flex-direction: column; gap: 20px;">
      <div class="header-section">
        <h2 class="title-gradient" style="font-size: 26px; margin-bottom: 4px;">University Departments</h2>
        <p class="subtitle" style="font-size: 13px; color: var(--text-secondary);">Manage campus divisions, locations, and assign department heads</p>
      </div>

      <div class="table-container glass-panel" style="padding: 20px;">
        <table style="width: 100%; border-collapse: collapse;">
          <thead>
            <tr style="border-bottom: 1px solid var(--border-color); text-align: left; font-size: 12px; font-weight: 600; color: var(--text-secondary); text-transform: uppercase;">
              <th style="padding: 10px 12px;">Code</th>
              <th style="padding: 10px 12px;">Name</th>
              <th style="padding: 10px 12px;">Location</th>
              <th style="padding: 10px 12px;">Head of Dept</th>
              <th style="padding: 10px 12px;">Description</th>
            </tr>
          </thead>
          <tbody>
            @for (d of departments(); track d.id) {
              <tr style="border-bottom: 1px solid var(--border-color); font-size: 13px;">
                <td style="padding: 12px;"><span style="font-family: monospace; background: rgba(255, 255, 255, 0.05); padding: 2px 6px; border-radius: 4px; font-weight: 600;">{{ d.code }}</span></td>
                <td style="padding: 12px;">{{ d.name }}</td>
                <td style="padding: 12px;">{{ d.location }}</td>
                <td style="padding: 12px;">{{ d.headName || 'Not Assigned' }}</td>
                <td style="padding: 12px; color: var(--text-secondary);">{{ d.description }}</td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `
})
export class DepartmentsComponent implements OnInit {
  public departments = signal<DepartmentResponse[]>([]);

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.apiService.get<DepartmentResponse[]>('departments').subscribe(res => {
      this.departments.set(res);
    });
  }
}
