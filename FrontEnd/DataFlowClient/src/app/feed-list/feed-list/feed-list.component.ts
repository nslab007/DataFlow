import { Component, OnInit } from '@angular/core';
import { FeedServiceService } from '../../services/feed-service.service';

@Component({
  selector: 'app-feed-list',
  standalone: true,
  imports: [],
  templateUrl: './feed-list.component.html',
  styleUrl: './feed-list.component.scss'
})
export class FeedListComponent implements OnInit {
  constructor(private feedService: FeedServiceService) {
    
  }
  ngOnInit(): void {
    this.feedService.getAll().subscribe(x=> {
      console.log(x);
    })
  }
}
