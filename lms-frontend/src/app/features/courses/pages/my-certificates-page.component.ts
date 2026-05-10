import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { CoursesFacadeService } from '../services/courses-facade.service';
import { CourseCertificate } from '../models/certificate.model';

@Component({
  selector: 'app-my-certificates-page',
  standalone: true,
  imports: [
    CommonModule,
    PageHeaderComponent,
    UiCardComponent
  ],
  templateUrl: './my-certificates-page.component.html',
  styleUrl: './my-certificates-page.component.scss'
})
export class MyCertificatesPageComponent {
  private readonly coursesFacade = inject(CoursesFacadeService);

  certificates: CourseCertificate[] = [];
  isLoading = true;
  errorMessage = '';

  constructor() {
    this.loadCertificates();
  }

  private loadCertificates(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.coursesFacade.getMyCertificates().subscribe((result) => {
      this.isLoading = false;
      if (result.success && result.data) {
        this.certificates = result.data;
      } else {
        this.errorMessage = result.message || 'Unable to load certificates.';
      }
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

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  retry(): void {
    this.loadCertificates();
  }
}
