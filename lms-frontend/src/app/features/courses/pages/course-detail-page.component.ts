import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { AuthService } from '../../../features/auth/services/auth.service';
import { CourseDetail } from '../models/course-detail.model';
import { Lesson } from '../models/lesson.model';
import { CourseCertificate } from '../models/certificate.model';
import { CoursesFacadeService } from '../services/courses-facade.service';

@Component({
  selector: 'app-course-detail-page',
  imports: [RouterLink, PageHeaderComponent, UiCardComponent],
  templateUrl: './course-detail-page.component.html',
  styleUrl: './course-detail-page.component.scss'
})
export class CourseDetailPageComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly coursesFacade = inject(CoursesFacadeService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  courseId = '';
  isLoading = true;
  isEnrolling = false;
  hasEnrolledSuccessfully = false;
  errorMessage = '';
  enrollMessage = '';
  enrollMessageType: 'success' | 'error' = 'success';
  course: CourseDetail | null = null;
  lessons: Lesson[] = [];
  isLoadingLessons = true;
  lessonsErrorMessage = '';
  certificate: CourseCertificate | null = null;
  isCourseCompleted = false;
  isLoadingCertificate = false;

  constructor() {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.isLoading = false;
      this.errorMessage = 'Course not found';
      return;
    }

    this.courseId = id;
    this.loadCourseById(id, true);
    this.loadLessonsByCourseId(id);
    this.loadCertificateStatus(id);
  }

  onEnroll(): void {
    if (!this.course || this.isEnrolling || this.hasEnrolledSuccessfully) {
      return;
    }

    this.isEnrolling = true;
    this.enrollMessage = '';

    this.coursesFacade.enrollCourse(this.course.id).subscribe((result) => {
      this.isEnrolling = false;

      if (result.success) {
        this.hasEnrolledSuccessfully = true;
        this.enrollMessageType = 'success';
        this.enrollMessage = result.message ?? 'Enrollment successful';
        this.loadCourseById(this.courseId, false);
        return;
      }

      this.enrollMessageType = 'error';
      this.enrollMessage = result.message ?? 'Unable to complete enrollment.';
    });
  }

  private loadCourseById(id: string, showLoader: boolean): void {
    if (showLoader) {
      this.isLoading = true;
    }

    this.coursesFacade.getCourseById(id).subscribe((result) => {
      this.isLoading = false;

      if (!result.success || !result.data) {
        this.errorMessage = result.message ?? 'Course not found';
        this.course = null;
        return;
      }

      this.course = result.data;
      this.errorMessage = '';
    });
  }

  private loadLessonsByCourseId(courseId: string): void {
    this.isLoadingLessons = true;
    this.lessonsErrorMessage = '';

    this.coursesFacade.getLessonsByCourseId(courseId).subscribe((result) => {
      this.isLoadingLessons = false;

      if (!result.success) {
        this.lessonsErrorMessage = result.message ?? 'Unable to load lessons.';
        this.lessons = [];
        return;
      }

      this.lessons = result.data.sort((a, b) => a.orderNumber - b.orderNumber);
      this.lessonsErrorMessage = '';
    });
  }

  loadCertificateStatus(courseId: string): void {
    this.isLoadingCertificate = true;
    
    // Check if course is completed
    this.coursesFacade.getCourseCompletionStatus(courseId).subscribe((result) => {
      if (result.success) {
        this.isCourseCompleted = result.data;
        
        // If course is completed, try to get certificate
        if (this.isCourseCompleted) {
          this.coursesFacade.checkAndGenerateCertificate(courseId).subscribe((certResult) => {
            this.isLoadingCertificate = false;
            if (certResult.success && certResult.data) {
              // Certificate was generated, load it
              this.loadCertificate(courseId);
            }
          });
        } else {
          this.isLoadingCertificate = false;
        }
      } else {
        this.isLoadingCertificate = false;
      }
    });
  }

  loadCertificate(courseId: string): void {
    this.coursesFacade.getMyCertificates().subscribe((result) => {
      if (result.success && result.data) {
        const certificate = result.data.find(c => c.courseId === courseId);
        this.certificate = certificate || null;
      }
    });
  }

  downloadCertificate(): void {
    if (this.certificate) {
      const downloadUrl = this.coursesFacade.downloadCertificatePdf(this.certificate.id);
      const link = document.createElement('a');
      link.href = downloadUrl;
      link.download = `${this.certificate.certificateNumber}.pdf`;
      link.target = '_blank';
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
    }
  }

  viewCertificate(): void {
    if (this.certificate) {
      const viewUrl = this.coursesFacade.downloadCertificatePdf(this.certificate.id);
      window.open(viewUrl, '_blank');
    }
  }

  get canCreateLesson(): boolean {
    const currentUser = this.authService.getCurrentUser();
    return currentUser ? (currentUser.role === 'Instructor' || currentUser.role === 'Admin') : false;
  }

  onCreateLesson(): void {
    if (this.courseId) {
      this.router.navigate(['/instructor/courses', this.courseId, 'lessons', 'create']);
    }
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }
}
