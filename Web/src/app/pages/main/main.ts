import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';

import {GithubService} from '../../services/github/github-service';

@Component({
  standalone: true,
  imports: [RouterLink],
  selector: 'app-main',
  styleUrl: './main.css',
  templateUrl: './main.html',
})

export class Main {

  protected GithubService = inject(GithubService);

  private totalusers: number = 0;
  private lastversion: string = '';
  constructor() {
    this.GithubService.getTotalDownloads().subscribe((total) => {
      this.totalusers = total;
    });
    this.GithubService.getLastVersion().subscribe((version) => {
      this.lastversion = version;
    });
  }

}
