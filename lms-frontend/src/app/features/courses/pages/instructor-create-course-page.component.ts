import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { CoursesFacadeService } from '../services/courses-facade.service';
import { CreateCourseRequest } from '../models/create-course-request.model';

@Component({
  selector: 'app-instructor-create-course-page',
  imports: [FormsModule, PageHeaderComponent, UiCardComponent],
  templateUrl: './instructor-create-course-page.component.html',
  styleUrl: './instructor-create-course-page.component.scss'
})
export class InstructorCreateCoursePageComponent {
  private readonly coursesFacade = inject(CoursesFacadeService);
  private readonly router = inject(Router);

  isLoading = false;
  errorMessage = '';
  successMessage = '';
  
  createCourseRequest: CreateCourseRequest = {
    code: '',
    title: '',
    description: '',
    category: '',
    status: 'Draft',
    lessonCount: 0
  };

  async onCreateCourse(): Promise<void> {
    if (!this.createCourseRequest.code || !this.createCourseRequest.title) {
      this.errorMessage = 'Code and title are required';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    try {
      const result = await this.coursesFacade.createCourse(this.createCourseRequest).toPromise();
      
      if (result?.success && result.data) {
        this.successMessage = 'Course created successfully!';
        
        // Redirect to course detail after a short delay
        setTimeout(() => {
          this.router.navigate(['/courses', result.data!.id]);
        }, 1500);
      } else {
        this.errorMessage = result?.message || 'Failed to create course';
      }
    } catch (error) {
      this.errorMessage = 'An error occurred while creating the course';
    } finally {
      this.isLoading = false;
    }
  }

  onStatusChange(status: string): void {
    this.createCourseRequest.status = status;
  }
}
