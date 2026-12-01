import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';

import {GithubService} from '../../services/github/github-service';
import { Observable } from 'rxjs';
import { AsyncPipe } from '@angular/common';

@Component({
  standalone: true,
  imports: [RouterLink, AsyncPipe],
  selector: 'app-main',
  styleUrl: './main.css',
  templateUrl: './main.html',
})
export class Main implements OnInit {
  protected GithubService = inject(GithubService);

  private totalUsers: Observable<number> | null = null;
  private lastVersion: Observable<string> | null = null;

  ngOnInit(): void {
    this.totalUsers = this.GithubService.getTotalDownloads();
    this.lastVersion = this.GithubService.getLastVersion();
  }
}
