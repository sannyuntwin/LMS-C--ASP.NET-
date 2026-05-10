import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { CourseSummary } from '../models/course-summary.model';
import { CoursesFacadeService } from '../services/courses-facade.service';

@Component({
  selector: 'app-my-courses-page',
  imports: [RouterLink, PageHeaderComponent, UiCardComponent],
  templateUrl: './my-courses-page.component.html',
  styleUrl: './my-courses-page.component.scss'
})
export class MyCoursesPageComponent {
  private readonly coursesFacade = inject(CoursesFacadeService);

  isLoading = true;
  errorMessage = '';
  courses: CourseSummary[] = [];

  constructor() {
    this.loadMyCourses();
  }

  private loadMyCourses(): void {
    this.coursesFacade.getMyCourses().subscribe((result) => {
      this.isLoading = false;

      if (!result.success) {
        this.errorMessage = result.message ?? 'Unable to load enrolled courses.';
        this.courses = [];
        return;
      }

      this.courses = result.data;
      this.errorMessage = '';
    });
  }
}
