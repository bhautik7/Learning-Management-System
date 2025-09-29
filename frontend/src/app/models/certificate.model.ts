export interface Certificate {
  id: number;
  userId: number;
  courseId: number;
  certificateNumber: string;
  courseTitle: string;
  userFullName: string;
  completedAt: string;
  issuedAt: string;
  filePath?: string;
  downloadUrl?: string;
}

export interface GenerateCertificate {
  userId: number;
  courseId: number;
  courseTitle: string;
  userFullName: string;
  completedAt: string;
}
