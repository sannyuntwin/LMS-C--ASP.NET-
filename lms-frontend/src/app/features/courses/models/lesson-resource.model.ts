export interface LessonResource {
  id: string;
  lessonId: string;
  fileName: string;
  originalFileName: string;
  contentType: string;
  fileSize: number;
  uploadedAt: string;
  downloadUrl: string;
}
