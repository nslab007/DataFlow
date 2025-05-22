import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { FeedListComponent } from "./features/feed-list/feed-list/feed-list.component";

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, FeedListComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  title = 'DataFlowClient';
}
