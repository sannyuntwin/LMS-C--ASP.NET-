import { CourseStatus } from './course-summary.model';

export interface CourseDetail {
  id: string;
  code: string;
  title: string;
  description: string;
  category: string;
  status: CourseStatus;
  lessonCount: number;
  enrollmentCount: number;
}
