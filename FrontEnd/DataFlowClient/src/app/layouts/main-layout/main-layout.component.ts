import { Component, OnDestroy, OnInit } from '@angular/core';
import { RouterModule, RouterOutlet } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { ClientNotificationService } from '../../services/client-notification.service';
@Component({
  selector: 'app-main-layout',
  standalone: true,
  // RouterModule is required to make <a routerLink work
  imports: [RouterOutlet, MatToolbarModule, MatButtonModule, RouterModule],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.scss',
})
export class MainLayoutComponent implements OnInit, OnDestroy {
  constructor(private notificationService: ClientNotificationService) {}

  ngOnInit(): void {
    /* SignalR is initialized here as this layout is only activated if the user is connected */
    this.notificationService.startConnection();
    this.notificationService.listenToMessage();
  }

  ngOnDestroy(): void {
    this.notificationService.disconnect();
    console.log('main layout destroyed');
  }
}
