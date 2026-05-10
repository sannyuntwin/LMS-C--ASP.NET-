import { Component, inject, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UiCardComponent } from '../ui-card/ui-card.component';
import { CourseCertificate } from '../../../features/courses/models/certificate.model';

@Component({
  selector: 'app-course-completion-modal',
  standalone: true,
  imports: [
    CommonModule,
    UiCardComponent
  ],
  templateUrl: './course-completion-modal.component.html',
  styleUrl: './course-completion-modal.component.scss'
})
export class CourseCompletionModalComponent {
  @Input() isVisible = false;
  @Input() courseTitle = '';
  @Input() courseCode = '';
  @Input() certificate: CourseCertificate | null = null;
  @Output() close = new EventEmitter<void>();
  @Output() downloadCertificate = new EventEmitter<void>();
  @Output() viewCertificate = new EventEmitter<void>();

  onClose(): void {
    this.close.emit();
  }

  onDownloadCertificate(): void {
    this.downloadCertificate.emit();
  }

  onViewCertificate(): void {
    this.viewCertificate.emit();
  }

  onAnimationEnd(): void {
    // Add any animation completion logic if needed
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }
}
