import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, catchError, of } from 'rxjs';
import { ApiResult } from '../../../core/models/api-result.model';
import { PagedResult } from '../../../core/models/paged-result.model';
import { ApiService } from '../../../core/services/api.service';
import { MOCK_COURSE_LIST } from '../data/mock-course-list';
import { CreateCourseRequest } from '../models/create-course-request.model';
import { CreateLessonRequest } from '../models/create-lesson-request.model';
import { CourseDetail } from '../models/course-detail.model';
import { Lesson } from '../models/lesson.model';
import { LessonDetail } from '../models/lesson-detail.model';
import { LessonResource } from '../models/lesson-resource.model';
import { UploadResourceResponse } from '../models/upload-resource-response.model';
import { MyCourse } from '../models/my-course.model';
import { CourseStatus, CourseSummary } from '../models/course-summary.model';
import { 
  Quiz, 
  QuizQuestion, 
  QuizAttempt, 
  QuizResult, 
  CreateQuizRequest, 
  CreateQuizQuestionRequest, 
  SubmitQuizRequest 
} from '../models/quiz.model';
import { 
  CourseCertificate, 
  CertificateValidation 
} from '../models/certificate.model';

export type CourseQuery = {
  search: string;
  status: '' | CourseStatus;
  pageNumber: number;
  pageSize: number;
};

@Injectable({ providedIn: 'root' })
export class CoursesFacadeService {
  constructor(private readonly apiService: ApiService) {}

  getMyCourses(): Observable<ApiResult<MyCourse[]>> {
    return this.apiService.get<ApiResult<MyCourse[]>>('/api/my-courses').pipe(
      catchError(() =>
        of({
          success: false,
          message: 'Unable to load your enrolled courses right now. Please try again shortly.',
          data: []
        })
      )
    );
  }

  enrollCourse(courseId: string): Observable<ApiResult<string | null>> {
    return this.apiService.post<ApiResult<string>>(`/api/courses/${courseId}/enroll`, {}).pipe(
      catchError((error: unknown) => {
        if (error instanceof HttpErrorResponse) {
          const serverMessage =
            typeof error.error?.message === 'string' ? error.error.message : undefined;

          if (error.status === 400 || error.status === 404) {
            return of({
              success: false,
              message: serverMessage ?? 'Unable to complete enrollment.',
              data: null
            });
          }
        }

        return of({
          success: false,
          message: 'Enrollment service is currently unavailable. Please try again shortly.',
          data: null
        });
      })
    );
  }

  getCourseById(id: string): Observable<ApiResult<CourseDetail | null>> {
    return this.apiService.get<ApiResult<CourseDetail>>(`/api/courses/${id}`).pipe(
      catchError((error: unknown) => {
        if (error instanceof HttpErrorResponse && error.status === 404) {
          const serverMessage =
            typeof error.error?.message === 'string' ? error.error.message : 'Course not found';

          return of({
            success: false,
            message: serverMessage,
            data: null
          });
        }

        const mockCourse = this.getMockCourseDetailById(id);
        if (mockCourse) {
          return of({
            success: true,
            message: 'Showing fallback mock detail because API is unavailable.',
            data: mockCourse
          });
        }

        return of({
          success: false,
          message: 'Course not found',
          data: null
        });
      })
    );
  }

  getLessonsByCourseId(courseId: string): Observable<ApiResult<Lesson[]>> {
    return this.apiService.get<ApiResult<Lesson[]>>(`/api/courses/${courseId}/lessons`).pipe(
      catchError((error: unknown) => {
        if (error instanceof HttpErrorResponse) {
          const serverMessage =
            typeof error.error?.message === 'string' ? error.error.message : undefined;

          if (error.status === 404) {
            return of({
              success: false,
              message: serverMessage ?? 'Lessons not found for this course.',
              data: []
            });
          }
        }

        return of({
          success: false,
          message: 'Unable to load lessons right now. Please try again shortly.',
          data: []
        });
      })
    );
  }

  getLessonById(courseId: string, lessonId: string): Observable<ApiResult<LessonDetail>> {
    return this.apiService.get<ApiResult<LessonDetail>>(`/api/courses/${courseId}/lessons/${lessonId}`).pipe(
      catchError((error: unknown) => {
        if (error instanceof HttpErrorResponse) {
          const serverMessage =
            typeof error.error?.message === 'string' ? error.error.message : undefined;

          if (error.status === 404) {
            return of({
              success: false,
              message: serverMessage ?? 'Lesson not found.',
              data: {} as LessonDetail
            });
          }
        }

        return of({
          success: false,
          message: 'Unable to load lesson right now. Please try again shortly.',
          data: {} as LessonDetail
        });
      })
    );
  }

  completeLesson(courseId: string, lessonId: string): Observable<ApiResult<string>> {
    return this.apiService.post<ApiResult<string>>(`/api/courses/${courseId}/lessons/${lessonId}/complete`, {}).pipe(
      catchError((error: unknown) => {
        if (error instanceof HttpErrorResponse) {
          const serverMessage =
            typeof error.error?.message === 'string' ? error.error.message : undefined;

          if (error.status === 404) {
            return of({
              success: false,
              message: serverMessage ?? 'Lesson not found.',
              data: ''
            });
          }
        }

        return of({
          success: false,
          message: 'Unable to complete lesson right now. Please try again shortly.',
          data: ''
        });
      })
    );
  }

  createCourse(request: CreateCourseRequest): Observable<ApiResult<CourseDetail>> {
    return this.apiService.post<ApiResult<CourseDetail>>('/api/instructor/courses', request).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 403) {
          return of({
            success: false,
            message: 'You do not have permission to create courses.',
            data: null as any
          });
        }
        
        return of({
          success: false,
          message: 'Unable to create course right now. Please try again shortly.',
          data: null as any
        });
      })
    );
  }

  createLesson(courseId: string, request: CreateLessonRequest): Observable<ApiResult<LessonDetail>> {
    return this.apiService.post<ApiResult<LessonDetail>>(`/api/instructor/courses/${courseId}/lessons`, request).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 403) {
          return of({
            success: false,
            message: 'You do not have permission to create lessons.',
            data: null as any
          });
        }
        
        return of({
          success: false,
          message: 'Unable to create lesson right now. Please try again shortly.',
          data: null as any
        });
      })
    );
  }

  getInstructorCourses(): Observable<ApiResult<CourseSummary[]>> {
    return this.apiService.get<ApiResult<CourseSummary[]>>('/api/instructor/courses').pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 403) {
          return of({
            success: false,
            message: 'You do not have permission to view instructor courses.',
            data: []
          });
        }
        
        return of({
          success: false,
          message: 'Unable to load your courses right now. Please try again shortly.',
          data: []
        });
      })
    );
  }

  getCourses(query: CourseQuery): Observable<ApiResult<PagedResult<CourseSummary>>> {
    return this.apiService
      .get<ApiResult<PagedResult<CourseSummary>>>('/api/courses', {
        params: {
          search: query.search,
          status: query.status,
          pageNumber: query.pageNumber,
          pageSize: query.pageSize
        }
      })
      .pipe(catchError(() => of(this.getMockPagedResult(query))));
  }

  private getMockPagedResult(query: CourseQuery): ApiResult<PagedResult<CourseSummary>> {
    const search = query.search.trim().toLowerCase();

    const filteredItems = MOCK_COURSE_LIST.filter((item) => {
      const matchesSearch =
        search.length === 0 ||
        item.title.toLowerCase().includes(search) ||
        item.code.toLowerCase().includes(search);

      const matchesStatus = query.status.length === 0 || item.status === query.status;
      return matchesSearch && matchesStatus;
    });

    const startIndex = (query.pageNumber - 1) * query.pageSize;
    const pageItems = filteredItems.slice(startIndex, startIndex + query.pageSize);

    return {
      success: true,
      message: 'Mock fallback response. Backend /api/courses endpoint is not available yet.',
      data: {
        items: pageItems,
        pageNumber: query.pageNumber,
        pageSize: query.pageSize,
        totalCount: filteredItems.length
      }
    };
  }

  private getMockCourseDetailById(id: string): CourseDetail | null {
    const numericId = Number.parseInt(id, 10);
    const summaryByNumeric = Number.isNaN(numericId) ? null : MOCK_COURSE_LIST[numericId - 1];
    const summary = MOCK_COURSE_LIST.find((item) => item.id === id) ?? summaryByNumeric ?? null;
    if (!summary) {
      return null;
    }

    const descriptions: Record<string, string> = {
      'c-001': 'Overview of platform structure, learner journeys, and content lifecycle in the LMS.',
      'c-002': 'Build quizzes and assessments with scoring rules and practical evaluation strategies.',
      'c-003': 'Step-by-step training path for instructors to publish courses and track learner outcomes.',
      'c-004': 'Archived curriculum and governance notes for historical programs and audits.'
    };

    return {
      id: summary.id,
      code: summary.code,
      title: summary.title,
      description:
        descriptions[summary.id] ??
        'Fallback mock description. Backend detail endpoint is currently unavailable.',
      category: summary.category,
      status: summary.status,
      lessonCount: summary.lessonCount,
      enrollmentCount: summary.enrollmentCount
    };
  }

  uploadLessonResource(lessonId: string, file: File): Observable<ApiResult<UploadResourceResponse>> {
    const formData = new FormData();
    formData.append('file', file);

    return this.apiService.post<ApiResult<UploadResourceResponse>>(`/api/instructor/lessons/${lessonId}/resources`, formData).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 403) {
          return of({
            success: false,
            message: 'You do not have permission to upload resources.',
            data: null as any
          });
        }
        
        return of({
          success: false,
          message: 'Unable to upload resource right now. Please try again shortly.',
          data: null as any
        });
      })
    );
  }

  getLessonResources(lessonId: string): Observable<ApiResult<LessonResource[]>> {
    return this.apiService.get<ApiResult<LessonResource[]>>(`/api/lessons/${lessonId}/resources`).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: 'Unable to load lesson resources.',
          data: []
        });
      })
    );
  }

  deleteLessonResource(resourceId: string): Observable<ApiResult<string>> {
    return this.apiService.delete<ApiResult<string>>(`/api/instructor/resources/${resourceId}`).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 403) {
          return of({
            success: false,
            message: 'You do not have permission to delete resources.',
            data: null as any
          });
        }
        
        return of({
          success: false,
          message: 'Unable to delete resource right now. Please try again shortly.',
          data: null as any
        });
      })
    );
  }

  // Quiz methods for instructors
  createQuiz(lessonId: string, request: CreateQuizRequest): Observable<ApiResult<Quiz>> {
    return this.apiService.post<ApiResult<Quiz>>(`/api/instructor/lessons/${lessonId}/quizzes`, request).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 403) {
          return of({
            success: false,
            message: 'You do not have permission to create quizzes.',
            data: null as any
          });
        }
        
        return of({
          success: false,
          message: 'Unable to create quiz. Please try again.',
          data: null as any
        });
      })
    );
  }

  updateQuiz(quizId: string, request: CreateQuizRequest): Observable<ApiResult<Quiz>> {
    return this.apiService.put<ApiResult<Quiz>>(`/api/instructor/quizzes/${quizId}`, request).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: 'Unable to update quiz. Please try again.',
          data: null as any
        });
      })
    );
  }

  deleteQuiz(quizId: string): Observable<ApiResult<boolean>> {
    return this.apiService.delete<ApiResult<boolean>>(`/api/instructor/quizzes/${quizId}`).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: 'Unable to delete quiz. Please try again.',
          data: false
        });
      })
    );
  }

  getQuizzesByLesson(lessonId: string): Observable<ApiResult<Quiz[]>> {
    return this.apiService.get<ApiResult<Quiz[]>>(`/api/instructor/lessons/${lessonId}/quizzes`).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: 'Unable to load quizzes.',
          data: []
        });
      })
    );
  }

  addQuizQuestion(quizId: string, request: CreateQuizQuestionRequest): Observable<ApiResult<QuizQuestion>> {
    return this.apiService.post<ApiResult<QuizQuestion>>(`/api/instructor/quizzes/${quizId}/questions`, request).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: 'Unable to add question. Please try again.',
          data: null as any
        });
      })
    );
  }

  // Quiz methods for students
  getQuizForStudent(lessonId: string): Observable<ApiResult<Quiz>> {
    return this.apiService.get<ApiResult<Quiz>>(`/api/lessons/${lessonId}/quiz`).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 404) {
          return of({
            success: false,
            message: 'No quiz available for this lesson.',
            data: null as any
          });
        }
        
        return of({
          success: false,
          message: 'Unable to load quiz.',
          data: null as any
        });
      })
    );
  }

  startQuiz(quizId: string): Observable<ApiResult<QuizAttempt>> {
    return this.apiService.post<ApiResult<QuizAttempt>>(`/api/quizzes/${quizId}/start`, {}).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: error.error?.message || 'Unable to start quiz.',
          data: null as any
        });
      })
    );
  }

  submitQuiz(quizId: string, request: SubmitQuizRequest): Observable<ApiResult<QuizResult>> {
    return this.apiService.post<ApiResult<QuizResult>>(`/api/quizzes/${quizId}/submit`, request).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: error.error?.message || 'Unable to submit quiz.',
          data: null as any
        });
      })
    );
  }

  getQuizAttempts(quizId: string): Observable<ApiResult<QuizAttempt[]>> {
    return this.apiService.get<ApiResult<QuizAttempt[]>>(`/api/quizzes/${quizId}/attempts`).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: 'Unable to load quiz attempts.',
          data: []
        });
      })
    );
  }

  // Certificate methods
  getMyCertificates(): Observable<ApiResult<CourseCertificate[]>> {
    return this.apiService.get<ApiResult<CourseCertificate[]>>('/api/my-certificates').pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: 'Unable to load certificates.',
          data: []
        });
      })
    );
  }

  getCertificateById(certificateId: string): Observable<ApiResult<CourseCertificate>> {
    return this.apiService.get<ApiResult<CourseCertificate>>(`/api/certificates/${certificateId}`).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 403) {
          return of({
            success: false,
            message: 'You do not have permission to view this certificate.',
            data: null as any
          });
        }
        
        return of({
          success: false,
          message: 'Unable to load certificate.',
          data: null as any
        });
      })
    );
  }

  downloadCertificatePdf(certificateId: string): string {
    return `/api/certificates/${certificateId}/pdf`;
  }

  generateCertificate(courseId: string): Observable<ApiResult<CourseCertificate>> {
    return this.apiService.post<ApiResult<CourseCertificate>>(`/api/courses/${courseId}/generate-certificate`, {}).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: error.error?.message || 'Unable to generate certificate.',
          data: null as any
        });
      })
    );
  }

  checkAndGenerateCertificate(courseId: string): Observable<ApiResult<boolean>> {
    return this.apiService.post<ApiResult<boolean>>(`/api/courses/${courseId}/check-certificate`, {}).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: error.error?.message || 'Unable to check certificate status.',
          data: false
        });
      })
    );
  }

  getCourseCompletionStatus(courseId: string): Observable<ApiResult<boolean>> {
    return this.apiService.get<ApiResult<boolean>>(`/api/courses/${courseId}/completion-status`).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: 'Unable to check completion status.',
          data: false
        });
      })
    );
  }

  validateCertificate(certificateNumber: string): Observable<ApiResult<CertificateValidation>> {
    return this.apiService.get<ApiResult<CertificateValidation>>(`/api/certificates/validate/${certificateNumber}`).pipe(
      catchError((error: HttpErrorResponse) => {
        return of({
          success: false,
          message: 'Unable to validate certificate.',
          data: null as any
        });
      })
    );
  }

  // Dashboard statistics methods
  getAdminDashboardStats(): Observable<any> {
    return this.apiService.get<ApiResult<any>>('/api/dashboard/admin').pipe(
      catchError(() => of({
        success: false,
        message: 'Unable to load admin dashboard stats.',
        data: {
          totalCourses: 0,
          totalStudents: 0,
          completedLessons: 0,
          recentActivity: []
        }
      }))
    );
  }

  getInstructorDashboardStats(): Observable<any> {
    return this.apiService.get<ApiResult<any>>('/api/dashboard/instructor').pipe(
      catchError(() => of({
        success: false,
        message: 'Unable to load instructor dashboard stats.',
        data: {
          totalCourses: 0,
          totalStudents: 0,
          completedLessons: 0,
          recentActivity: []
        }
      }))
    );
  }

  getStudentDashboardStats(): Observable<any> {
    return this.apiService.get<ApiResult<any>>('/api/dashboard/student').pipe(
      catchError(() => of({
        success: false,
        message: 'Unable to load student dashboard stats.',
        data: {
          enrolledCourses: 0,
          completedLessons: 0,
          recentActivity: []
        }
      }))
    );
  }
}
