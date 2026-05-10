export interface CourseCertificate {
  id: string;
  userId: string;
  userName: string;
  courseId: string;
  courseTitle: string;
  courseCode: string;
  certificateNumber: string;
  pdfUrl: string;
  issuedAt: string;
}

export interface CertificateValidation {
  certificateNumber: string;
  studentName: string;
  courseTitle: string;
  courseCode: string;
  issuedAt: string;
  isValid: boolean;
}
