import { inject, Injectable, Service } from '@angular/core';
import { map, Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class GithubService {
  private http = inject(HttpClient);
  private apiUrl = 'https://api.github.com/repos/Patriks53121/FinanceApp/releases';

  getTotalDownloads(): Observable<number> {
    return this.http.get<any[]>(this.apiUrl).pipe(
      map((releases) =>
        releases.reduce((total, release) => {
          const releaseDownloads = release.assets.reduce(
            (sum: number, asset: any) => sum + asset.download_count,
            0,
          );
          return total + releaseDownloads;
        }, 0),
      ),
    );
  }

  getLastVersion(): Observable<string> {
    return this.http.get<any[]>(this.apiUrl).pipe(
      map((releases) => {
        if (releases.length > 0) {
          return releases[0].tag_name;
        } else {
          return 'No releases found';
        }
      }),
    );
  }
}
