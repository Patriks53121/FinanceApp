import { inject, Injectable} from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { catchError, Observable, throwError } from 'rxjs';

import { FeedbackModel } from '../../models/feedback-model';
@Injectable({ providedIn: 'root' })
export class FeedbackService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5018/api';

  getFeedbacks(): Observable<FeedbackModel[]> {
    return this.http.get<FeedbackModel[]>(`${this.apiUrl}/feedback`).pipe(
      catchError((error: HttpErrorResponse) => {
        return this.catchHttpError(error);
      }),
    );
  }
  getFeedbackById(id: string): Observable<FeedbackModel> {
    return this.http.get<FeedbackModel>(`${this.apiUrl}/feedback/${id}`).pipe(
      catchError((error: HttpErrorResponse) => {
        return this.catchHttpError(error);
      }),
    );
  }
  createFeedback(feedback: FeedbackModel): Observable<FeedbackModel> {
    console.log(feedback);
    return this.http.post<FeedbackModel>(`${this.apiUrl}/feedback`, feedback).pipe(
      catchError((error: HttpErrorResponse) => {
        return this.catchHttpError(error);
      })
    );
  }
  catchHttpError(error: HttpErrorResponse) {
    let message = 'Something went wrong. Please try again.';

    if (error.status === 0) {
      message = 'Cannot reach server. Check your internet connection.';
    } else if (error.status >= 500) {
      message = 'Server error. Please try again later.';
    } else if (error.status === 400) {
      message = 'Invalid request. Please review your input.';
    }

    return throwError(() => new Error(message));
  }
}
