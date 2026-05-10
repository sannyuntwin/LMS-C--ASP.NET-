import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { CoursesFacadeService } from '../services/courses-facade.service';
import { CourseSummary } from '../models/course-summary.model';

@Component({
  selector: 'app-instructor-courses-page',
  imports: [PageHeaderComponent, UiCardComponent],
  templateUrl: './instructor-courses-page.component.html',
  styleUrl: './instructor-courses-page.component.scss'
})
export class InstructorCoursesPageComponent {
  private readonly coursesFacade = inject(CoursesFacadeService);
  private readonly router = inject(Router);

  isLoading = true;
  errorMessage = '';
  courses: CourseSummary[] = [];

  constructor() {
    this.loadInstructorCourses();
  }

  loadInstructorCourses(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.coursesFacade.getInstructorCourses().subscribe((result) => {
      this.isLoading = false;

      if (result.success && result.data) {
        this.courses = result.data;
        this.errorMessage = '';
      } else {
        this.errorMessage = result.message || 'Failed to load your courses';
        this.courses = [];
      }
    });
  }

  onViewCourse(courseId: string): void {
    this.router.navigate(['/courses', courseId]);
  }

  onAddLesson(courseId: string): void {
    this.router.navigate(['/instructor/courses', courseId, 'lessons', 'create']);
  }

  onCreateCourse(): void {
    this.router.navigate(['/instructor/courses/create']);
  }
}
