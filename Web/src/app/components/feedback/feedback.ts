import { Component, inject, viewChild } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';

import { FeedbackService } from '../../services/feedback/feedback-service';
import { FeedbackModel } from '../../models/feedback-model';
@Component({
  standalone: true,
  imports: [FormsModule],
  selector: 'app-feedback',
  styleUrl: './feedback.css',
  templateUrl: './feedback.html',
})
export class Feedback {
  protected feedbackService = inject(FeedbackService);
  readonly feedbackForm = viewChild<NgForm>('feedbackForm');
  readonly stars = [1, 2, 3, 4, 5];

  username = '';
  email = '';
  description = '';
  rating: number | null = null;

  setRating(value: number): void {
    this.rating = value;
  }

  createFeedback(feedback: FeedbackModel) {
    return this.feedbackService.createFeedback(feedback);
  }

  submitFeedback(): void {
    if (
      this.rating === null ||
      !this.username.trim() ||
      !this.email.trim() ||
      !this.description.trim()
    )
      return;

    const feedback: FeedbackModel = {
      id: crypto.randomUUID(),
      username: this.username,
      email: this.email,
      description: this.description,
      rating: this.rating,
      createdAt: null,
    };

    this.createFeedback(feedback).subscribe({
      next: () => {
        this.feedbackForm()?.resetForm({});
        this.rating = null;
      },
      error: (error) => console.error('Feedback submission failed:', error),
    });
  }
}
