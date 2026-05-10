import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, catchError, of } from 'rxjs';
import { ApiResult } from '../../../core/models/api-result.model';
import { PagedResult } from '../../../core/models/paged-result.model';
import { ApiService } from '../../../core/services/api.service';
import { MOCK_COURSE_LIST } from '../data/mock-course-list';
import { CourseDetail } from '../models/course-detail.model';
import { CourseStatus, CourseSummary } from '../models/course-summary.model';

export type CourseQuery = {
  search: string;
  status: '' | CourseStatus;
  pageNumber: number;
  pageSize: number;
};

@Injectable({ providedIn: 'root' })
export class CoursesFacadeService {
  constructor(private readonly apiService: ApiService) {}

  getMyCourses(): Observable<ApiResult<CourseSummary[]>> {
    return this.apiService.get<ApiResult<CourseSummary[]>>('/api/my-courses').pipe(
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
}
