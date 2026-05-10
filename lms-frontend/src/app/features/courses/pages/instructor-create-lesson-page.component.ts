import { Component, inject } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { CoursesFacadeService } from '../services/courses-facade.service';
import { CreateLessonRequest } from '../models/create-lesson-request.model';
import { LessonResource } from '../models/lesson-resource.model';
import { UploadResourceResponse } from '../models/upload-resource-response.model';

@Component({
  selector: 'app-instructor-create-lesson-page',
  imports: [FormsModule, PageHeaderComponent, UiCardComponent],
  templateUrl: './instructor-create-lesson-page.component.html',
  styleUrl: './instructor-create-lesson-page.component.scss'
})
export class InstructorCreateLessonPageComponent {
  private readonly coursesFacade = inject(CoursesFacadeService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  isLoading = false;
  errorMessage = '';
  successMessage = '';
  courseId = '';
  createdLessonId = '';
  isUploading = false;
  uploadMessage = '';
  selectedFiles: FileList | null = null;
  uploadedResources: UploadResourceResponse[] = [];
  
  createLessonRequest: CreateLessonRequest = {
    title: '',
    description: '',
    orderNumber: 1,
    durationMinutes: 30,
    isPreview: false,
    content: ''
  };

  constructor() {
    // Get courseId from route parameters
    this.courseId = this.route.snapshot.paramMap.get('courseId') || '';
    
    if (!this.courseId) {
      this.errorMessage = 'Course ID is required';
    }
  }

  async onCreateLesson(): Promise<void> {
    if (!this.courseId) {
      this.errorMessage = 'Course ID is required';
      return;
    }

    if (!this.createLessonRequest.title || this.createLessonRequest.orderNumber <= 0) {
      this.errorMessage = 'Title and positive order number are required';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    try {
      const result = await this.coursesFacade.createLesson(this.courseId, this.createLessonRequest).toPromise();
      
      if (result?.success && result.data) {
        this.createdLessonId = result.data.id;
        this.successMessage = 'Lesson created successfully!';
        
        // If there are files to upload, upload them now
        if (this.selectedFiles && this.selectedFiles.length > 0) {
          await this.uploadResources();
        } else {
          // Redirect to course detail after a short delay
          setTimeout(() => {
            this.router.navigate(['/courses', this.courseId]);
          }, 1500);
        }
      } else {
        this.errorMessage = result?.message || 'Failed to create lesson';
      }
    } catch (error) {
      this.errorMessage = 'An error occurred while creating the lesson';
    } finally {
      this.isLoading = false;
    }
  }

  onFileSelect(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files) {
      this.selectedFiles = input.files;
    }
  }

  async uploadResources(): Promise<void> {
    if (!this.createdLessonId || !this.selectedFiles) {
      return;
    }

    this.isUploading = true;
    this.uploadMessage = '';

    try {
      const files = Array.from(this.selectedFiles);
      
      for (const file of files) {
        const result = await this.coursesFacade.uploadLessonResource(this.createdLessonId, file).toPromise();
        
        if (result?.success && result.data) {
          this.uploadedResources.push(result.data);
        } else {
          this.uploadMessage = result?.message || 'Failed to upload some files';
        }
      }

      if (this.uploadedResources.length > 0) {
        this.uploadMessage = `Successfully uploaded ${this.uploadedResources.length} file(s)`;
      }

      // Redirect to course detail after upload
      setTimeout(() => {
        this.router.navigate(['/courses', this.courseId]);
      }, 1500);
    } catch (error) {
      this.uploadMessage = 'An error occurred while uploading files';
    } finally {
      this.isUploading = false;
    }
  }

  formatFileSize(bytes: number): string {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
  }

  onPreviewChange(isPreview: boolean): void {
    this.createLessonRequest.isPreview = isPreview;
  }
}
