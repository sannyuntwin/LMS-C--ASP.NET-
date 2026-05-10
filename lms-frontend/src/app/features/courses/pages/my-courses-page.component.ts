import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { MyCourse } from '../models/my-course.model';
import { CourseCertificate } from '../models/certificate.model';
import { CoursesFacadeService } from '../services/courses-facade.service';
import { Observable, of } from 'rxjs';

@Component({
  selector: 'app-my-courses-page',
  imports: [RouterLink, PageHeaderComponent, UiCardComponent],
  templateUrl: './my-courses-page.component.html',
  styleUrl: './my-courses-page.component.scss'
})
export class MyCoursesPageComponent implements OnInit {
  private readonly coursesFacade = inject(CoursesFacadeService);

  isLoading = true;
  errorMessage = '';
  courses: MyCourse[] = [];
  certificates: CourseCertificate[] = [];
  isLoadingCertificates = true;
  certificatesErrorMessage = '';

  constructor() {
    this.loadMyCourses();
    this.loadMyCertificates();
  }

  ngOnInit(): void {
    // Component is initialized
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

  private loadMyCertificates(): void {
    this.coursesFacade.getMyCertificates().subscribe((result) => {
      this.isLoadingCertificates = false;
      if (!result.success) {
        this.certificatesErrorMessage = result.message ?? 'Unable to load certificates.';
        this.certificates = [];
        return;
      }
      this.certificates = result.data;
      this.certificatesErrorMessage = '';
    });
  }

  get hasCourses(): boolean {
    return this.courses.length > 0;
  }

  get hasCertificates(): boolean {
    return this.certificates.length > 0;
  }

  get completedCoursesCount(): number {
    return this.courses.filter(course => course.progressPercentage === 100).length;
  }

  get inProgressCoursesCount(): number {
    return this.courses.filter(course => course.progressPercentage > 0 && course.progressPercentage < 100).length;
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  downloadCertificate(certificate: CourseCertificate): void {
    const downloadUrl = this.coursesFacade.downloadCertificatePdf(certificate.id);
    const link = document.createElement('a');
    link.href = downloadUrl;
    link.download = `${certificate.certificateNumber}.pdf`;
    link.target = '_blank';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }

  viewCertificate(certificate: CourseCertificate): void {
    const viewUrl = this.coursesFacade.downloadCertificatePdf(certificate.id);
    window.open(viewUrl, '_blank');
  }
}
