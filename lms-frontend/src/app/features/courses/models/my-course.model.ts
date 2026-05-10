export interface MyCourse {
  id: string;
  code: string;
  title: string;
  category: string;
  status: string;
  lessonCount: number;
  enrollmentCount: number;
  completedLessons: number;
  totalLessons: number;
  progressPercentage: number;
}
