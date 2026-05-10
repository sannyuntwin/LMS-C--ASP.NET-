export interface CreateCourseRequest {
  code: string;
  title: string;
  description: string;
  category: string;
  status: string;
  lessonCount: number;
}
