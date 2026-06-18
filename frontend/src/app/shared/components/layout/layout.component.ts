import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatBadgeModule } from '@angular/material/badge';
import { AuthService } from '../../../core/services/auth.service';
import { SignalrService } from '../../../core/services/signalr.service';
import { ApiService } from '../../../core/services/api.service';
import { NotificationResponse } from '../../../core/models/uims.models';
import { ToastrService } from 'ngx-toastr';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatButtonModule,
    MatIconModule,
    MatMenuModule,
    MatBadgeModule
  ],
  templateUrl: './layout.component.html',
  styleUrls: ['./layout.component.css']
})
export class LayoutComponent implements OnInit, OnDestroy {
  public unreadCount = signal(0);
  public notifications = signal<NotificationResponse[]>([]);
  private signalrSub!: Subscription;

  constructor(
    public authService: AuthService,
    public signalrService: SignalrService,
    private apiService: ApiService,
    private toastr: ToastrService,
    private router: Router
  ) {}

  ngOnInit() {
    const token = this.authService.token;
    if (token) {
      this.signalrService.startConnection(token);
      this.loadNotifications();
      this.loadUnreadCount();

      this.signalrSub = this.signalrService.notificationReceived.subscribe(n => {
        this.toastr.info(n.message, n.title);
        this.loadNotifications();
        this.loadUnreadCount();
      });
    }
  }

  ngOnDestroy() {
    this.signalrService.stopConnection();
    if (this.signalrSub) {
      this.signalrSub.unsubscribe();
    }
  }

  loadNotifications() {
    this.apiService.get<NotificationResponse[]>('notifications').subscribe(res => {
      this.notifications.set(res);
    });
  }

  loadUnreadCount() {
    this.apiService.get<{ count: number }>('notifications/unread-count').subscribe(res => {
      this.unreadCount.set(res.count);
    });
  }

  markAsRead(n: NotificationResponse) {
    if (!n.isRead) {
      this.apiService.put(`notifications/${n.id}/read`, {}).subscribe(() => {
        this.loadNotifications();
        this.loadUnreadCount();
      });
    }
  }

  markAllRead() {
    this.apiService.put('notifications/read-all', {}).subscribe(() => {
      this.loadNotifications();
      this.loadUnreadCount();
    });
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
