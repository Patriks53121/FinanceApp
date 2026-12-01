import { Component, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { FeedbackModel } from '../../models/feedback-model';

import { Feedback } from '../../components/feedback/feedback';
import { FeedbackService} from '../../services/feedback/feedback-service';
import { AsyncPipe, DatePipe, SlicePipe } from '@angular/common';

@Component({
  standalone: true,
  imports: [Feedback, AsyncPipe, SlicePipe, DatePipe],
  selector: 'app-contacts',
  styleUrl: './contacts.css',
  templateUrl: './contacts.html',
})
export class Contacts {
  feedbacks: Observable<FeedbackModel[]>;
  readonly stars = [1, 2, 3, 4, 5];
  selectedFeedback: FeedbackModel | null = null;

  constructor(private feedbackService: FeedbackService) {
    this.feedbacks = this.feedbackService.getFeedbacks();
  }

  activeOption: number | null = null;

  openOption(option: number) {
    if (this.activeOption !== null && this.activeOption === option) {
      this.activeOption = null;
      return;
    }
    this.activeOption = option;
  }

  openFeedbackModal(feedback: FeedbackModel): void {
    this.selectedFeedback = feedback;
  }

  closeFeedbackModal(): void {
    this.selectedFeedback = null;
  }
}
