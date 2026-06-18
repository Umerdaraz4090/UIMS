import { Injectable, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { NotificationResponse } from '../models/uims.models';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SignalrService {
  private hubConnection!: signalR.HubConnection;
  public notificationReceived = new Subject<NotificationResponse>();
  public isConnected = signal(false);

  constructor() {}

  public startConnection(token: string) {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('http://localhost:5000/hubs/notifications', {
        accessTokenFactory: () => token,
        skipNegotiation: true,
        transport: signalR.HttpTransportType.WebSockets
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => {
        this.isConnected.set(true);
        console.log('SignalR Notification Hub Connection Started');
      })
      .catch(err => {
        console.error('Error while starting SignalR connection: ' + err);
        this.isConnected.set(false);
      });

    this.hubConnection.on('ReceiveNotification', (notification: NotificationResponse) => {
      this.notificationReceived.next(notification);
    });
  }

  public stopConnection() {
    if (this.hubConnection) {
      this.hubConnection.stop().then(() => {
        this.isConnected.set(false);
        console.log('SignalR Hub Connection Stopped');
      });
    }
  }
}
