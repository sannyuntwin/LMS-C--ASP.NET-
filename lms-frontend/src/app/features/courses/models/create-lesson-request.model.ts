export interface CreateLessonRequest {
  title: string;
  description: string;
  orderNumber: number;
  durationMinutes: number;
  isPreview: boolean;
  content: string;
}
