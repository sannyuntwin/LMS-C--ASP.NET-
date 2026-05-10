import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { AuthService } from '../../../features/auth/services/auth.service';
import { LessonDetail } from '../models/lesson-detail.model';
import { LessonResource } from '../models/lesson-resource.model';
import { UploadResourceResponse } from '../models/upload-resource-response.model';
import { Quiz } from '../models/quiz.model';
import { CoursesFacadeService } from '../services/courses-facade.service';

@Component({
  selector: 'app-lesson-detail-page',
  imports: [RouterLink, PageHeaderComponent, UiCardComponent],
  templateUrl: './lesson-detail-page.component.html',
  styleUrl: './lesson-detail-page.component.scss'
})
export class LessonDetailPageComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly coursesFacade = inject(CoursesFacadeService);
  private readonly authService = inject(AuthService);

  courseId = '';
  lessonId = '';
  isLoading = true;
  errorMessage = '';
  lesson: LessonDetail | null = null;
  isCompleting = false;
  hasCompletedSuccessfully = false;
  completionMessage = '';
  completionMessageType: 'success' | 'error' = 'success';
  isLoadingResources = false;
  resources: LessonResource[] = [];
  isLoadingQuiz = false;
  quiz: Quiz | null = null;

  constructor() {
    const courseId = this.route.snapshot.paramMap.get('courseId');
    const lessonId = this.route.snapshot.paramMap.get('lessonId');
    
    if (!courseId || !lessonId) {
      this.isLoading = false;
      this.errorMessage = 'Invalid lesson URL';
      return;
    }

    this.courseId = courseId;
    this.lessonId = lessonId;
    this.loadLessonById(courseId, lessonId);
    this.loadLessonResources(lessonId);
  }

  private loadLessonById(courseId: string, lessonId: string): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.coursesFacade.getLessonById(courseId, lessonId).subscribe((result) => {
      this.isLoading = false;

      if (!result.success || !result.data) {
        this.errorMessage = result.message ?? 'Unable to load lesson.';
        this.lesson = null;
        return;
      }

      this.lesson = result.data;
      this.errorMessage = '';
      this.loadLessonResources(this.lessonId);
      this.loadQuiz(this.lessonId);
    });
  }

  loadQuiz(lessonId: string): void {
    this.isLoadingQuiz = true;
    this.coursesFacade.getQuizForStudent(lessonId).subscribe((result) => {
      this.isLoadingQuiz = false;
      if (result.success && result.data) {
        this.quiz = result.data;
      } else {
        this.quiz = null;
      }
    });
  }

  onCompleteLesson(): void {
    if (!this.lesson || this.isCompleting || this.hasCompletedSuccessfully) {
      return;
    }

    this.isCompleting = true;
    this.completionMessage = '';

    this.coursesFacade.completeLesson(this.courseId, this.lessonId).subscribe((result) => {
      this.isCompleting = false;

      if (result.success) {
        this.hasCompletedSuccessfully = true;
        this.completionMessageType = 'success';
        this.completionMessage = result.message ?? 'Lesson completed';
        return;
      }

      this.completionMessageType = 'error';
      this.completionMessage = result.message ?? 'Unable to complete lesson.';

      // If already completed, mark as completed to disable button
      if (result.message?.includes('already completed')) {
        this.hasCompletedSuccessfully = true;
      }
    });
  }

  private loadLessonResources(lessonId: string): void {
    this.isLoadingResources = true;

    this.coursesFacade.getLessonResources(lessonId).subscribe((result) => {
      this.isLoadingResources = false;

      if (result.success && result.data) {
        this.resources = result.data;
      } else {
        this.resources = [];
      }
    });
  }

  get canManageResources(): boolean {
    const currentUser = this.authService.getCurrentUser();
    return currentUser ? (currentUser.role === 'Instructor' || currentUser.role === 'Admin') : false;
  }

  formatFileSize(bytes: number): string {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString();
  }

  async deleteResource(resourceId: string): Promise<void> {
    if (!confirm('Are you sure you want to delete this resource?')) {
      return;
    }

    const result = await this.coursesFacade.deleteLessonResource(resourceId).toPromise();
    
    if (result?.success && result.data) {
        this.loadLessonResources(this.lessonId);
        this.loadQuiz(this.lessonId);
      }
  }
}
