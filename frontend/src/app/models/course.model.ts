export interface Course {
  id: number;
  title: string;
  description: string;
  thumbnailUrl?: string;
  videoUrl?: string;
  documentUrl?: string;
  duration: number;
  trainerId: number;
  trainerName: string;
  createdAt: string;
  updatedAt?: string;
  isActive: boolean;
  enrolledCount: number;
  isEnrolled: boolean;
  progressPercentage: number;
  isCompleted: boolean;
}

export interface CreateCourse {
  title: string;
  description: string;
  thumbnailUrl?: string;
  videoUrl?: string;
  documentUrl?: string;
  duration: number;
}

export interface CourseModule {
  id: number;
  title: string;
  content: string;
  videoUrl?: string;
  documentUrl?: string;
  order: number;
  duration: number;
  courseId: number;
  createdAt: string;
  updatedAt?: string;
  isCompleted: boolean;
}

export interface CreateCourseModule {
  title: string;
  content: string;
  videoUrl?: string;
  documentUrl?: string;
  order: number;
  duration: number;
}

export interface CourseEnrollment {
  id: number;
  userId: number;
  courseId: number;
  courseTitle: string;
  enrolledAt: string;
  completedAt?: string;
  progressPercentage: number;
  isCompleted: boolean;
}
