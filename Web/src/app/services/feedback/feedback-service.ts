import { inject, Injectable} from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { FeedbackModel } from '../../models/feedback-model';

@Injectable({providedIn: 'root'})
export class FeedbackService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5018/api';

  getFeedbacks(): Observable<FeedbackModel[]> {
    return this.http.get<FeedbackModel[]>(`${this.apiUrl}/feedback`);
  }
  getFeedbackById(id: string): Observable<FeedbackModel> {
    return this.http.get<FeedbackModel>(`${this.apiUrl}/feedback/${id}`);
  }
  createFeedback(feedback: FeedbackModel): Observable<FeedbackModel> {
    console.log(feedback);
    return this.http.post<FeedbackModel>(`${this.apiUrl}/feedback`, feedback);
  }
}
