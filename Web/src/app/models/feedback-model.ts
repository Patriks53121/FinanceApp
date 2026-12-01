export interface FeedbackModel {
  id: string;
  username: string;
  email: string;
  description: string;
  rating: number;
  createdAt: Date | null;
}
