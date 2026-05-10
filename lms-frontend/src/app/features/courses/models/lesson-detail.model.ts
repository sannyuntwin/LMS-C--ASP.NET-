export interface LessonDetail {
  id: string;
  courseId: string;
  title: string;
  description: string;
  orderNumber: number;
  durationMinutes: number;
  isPreview: boolean;
  content: string;
}
