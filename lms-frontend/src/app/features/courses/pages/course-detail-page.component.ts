import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { CourseDetail } from '../models/course-detail.model';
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

  courseId = '';
  isLoading = true;
  isEnrolling = false;
  hasEnrolledSuccessfully = false;
  errorMessage = '';
  enrollMessage = '';
  enrollMessageType: 'success' | 'error' = 'success';
  course: CourseDetail | null = null;

  constructor() {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.isLoading = false;
      this.errorMessage = 'Course not found';
      return;
    }

    this.courseId = id;
    this.loadCourseById(id, true);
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
}
