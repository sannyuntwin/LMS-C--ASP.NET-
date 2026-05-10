export type CourseStatus = 'Draft' | 'Published' | 'Archived';

export interface CourseSummary {
  id: string;
  code: string;
  title: string;
  category: string;
  status: CourseStatus;
  lessonCount: number;
  enrollmentCount: number;
}
