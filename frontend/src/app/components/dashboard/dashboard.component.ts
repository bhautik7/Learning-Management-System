import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { CourseService } from '../../services/course.service';
import { QuizService } from '../../services/quiz.service';
import { CertificateService } from '../../services/certificate.service';
import { AuthService } from '../../services/auth.service';
import { Course } from '../../models/course.model';
import { QuizAttempt } from '../../models/quiz.model';
import { Certificate } from '../../models/certificate.model';
import { User, UserRole } from '../../models/user.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="space-y-6">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Dashboard</h1>
        <p class="mt-1 text-sm text-gray-600">Welcome back, {{ currentUser?.firstName }}!</p>
      </div>

      <!-- Stats Cards -->
      <div class="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-4">
        <div class="card">
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <div class="w-8 h-8 bg-blue-500 rounded-md flex items-center justify-center">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.746 0 3.332.477 4.5 1.253v13C19.832 18.477 18.246 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"></path>
                </svg>
              </div>
            </div>
            <div class="ml-5 w-0 flex-1">
              <dl>
                <dt class="text-sm font-medium text-gray-500 truncate">Enrolled Courses</dt>
                <dd class="text-lg font-medium text-gray-900">{{ enrolledCourses.length }}</dd>
              </dl>
            </div>
          </div>
        </div>

        <div class="card">
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <div class="w-8 h-8 bg-green-500 rounded-md flex items-center justify-center">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4M7.835 4.697a3.42 3.42 0 001.946-.806 3.42 3.42 0 014.438 0 3.42 3.42 0 001.946.806 3.42 3.42 0 013.138 3.138 3.42 3.42 0 00.806 1.946 3.42 3.42 0 010 4.438 3.42 3.42 0 00-.806 1.946 3.42 3.42 0 01-3.138 3.138 3.42 3.42 0 00-1.946.806 3.42 3.42 0 01-4.438 0 3.42 3.42 0 00-1.946-.806 3.42 3.42 0 01-3.138-3.138 3.42 3.42 0 00-.806-1.946 3.42 3.42 0 010-4.438 3.42 3.42 0 00.806-1.946 3.42 3.42 0 013.138-3.138z"></path>
                </svg>
              </div>
            </div>
            <div class="ml-5 w-0 flex-1">
              <dl>
                <dt class="text-sm font-medium text-gray-500 truncate">Completed Courses</dt>
                <dd class="text-lg font-medium text-gray-900">{{ completedCourses.length }}</dd>
              </dl>
            </div>
          </div>
        </div>

        <div class="card">
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <div class="w-8 h-8 bg-yellow-500 rounded-md flex items-center justify-center">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v10a2 2 0 002 2h8a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-3 7h3m-3 4h3m-6-4h.01M9 16h.01"></path>
                </svg>
              </div>
            </div>
            <div class="ml-5 w-0 flex-1">
              <dl>
                <dt class="text-sm font-medium text-gray-500 truncate">Quiz Attempts</dt>
                <dd class="text-lg font-medium text-gray-900">{{ quizAttempts.length }}</dd>
              </dl>
            </div>
          </div>
        </div>

        <div class="card" *ngIf="isTrainee()">
          <div class="flex items-center">
            <div class="flex-shrink-0">
              <div class="w-8 h-8 bg-purple-500 rounded-md flex items-center justify-center">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4M7.835 4.697a3.42 3.42 0 001.946-.806 3.42 3.42 0 014.438 0 3.42 3.42 0 001.946.806 3.42 3.42 0 013.138 3.138 3.42 3.42 0 00.806 1.946 3.42 3.42 0 010 4.438 3.42 3.42 0 00-.806 1.946 3.42 3.42 0 01-3.138 3.138 3.42 3.42 0 00-1.946.806 3.42 3.42 0 01-4.438 0 3.42 3.42 0 00-1.946-.806 3.42 3.42 0 01-3.138-3.138 3.42 3.42 0 00-.806-1.946 3.42 3.42 0 010-4.438 3.42 3.42 0 00.806-1.946 3.42 3.42 0 013.138-3.138z"></path>
                </svg>
              </div>
            </div>
            <div class="ml-5 w-0 flex-1">
              <dl>
                <dt class="text-sm font-medium text-gray-500 truncate">Certificates</dt>
                <dd class="text-lg font-medium text-gray-900">{{ certificates.length }}</dd>
              </dl>
            </div>
          </div>
        </div>
      </div>

      <!-- Recent Activity -->
      <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <!-- Recent Courses -->
        <div class="card">
          <h3 class="text-lg font-medium text-gray-900 mb-4">Recent Courses</h3>
          <div class="space-y-3" *ngIf="enrolledCourses.length > 0">
            <div *ngFor="let course of enrolledCourses.slice(0, 3)" 
                 class="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
              <div>
                <h4 class="text-sm font-medium text-gray-900">{{ course.title }}</h4>
                <p class="text-xs text-gray-500">{{ course.trainerName }}</p>
              </div>
              <div class="text-right">
                <div class="text-sm font-medium text-gray-900">{{ course.progressPercentage }}%</div>
                <div class="w-16 bg-gray-200 rounded-full h-2 mt-1">
                  <div class="bg-primary-600 h-2 rounded-full" 
                       [style.width.%]="course.progressPercentage"></div>
                </div>
              </div>
            </div>
          </div>
          <div *ngIf="enrolledCourses.length === 0" class="text-center py-8 text-gray-500">
            <p>No enrolled courses yet.</p>
            <a routerLink="/courses" class="text-primary-600 hover:text-primary-500 text-sm font-medium">
              Browse courses
            </a>
          </div>
        </div>

        <!-- Recent Quiz Attempts -->
        <div class="card">
          <h3 class="text-lg font-medium text-gray-900 mb-4">Recent Quiz Attempts</h3>
          <div class="space-y-3" *ngIf="quizAttempts.length > 0">
            <div *ngFor="let attempt of quizAttempts.slice(0, 3)" 
                 class="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
              <div>
                <h4 class="text-sm font-medium text-gray-900">{{ attempt.quizTitle }}</h4>
                <p class="text-xs text-gray-500">{{ attempt.startedAt | date:'short' }}</p>
              </div>
              <div class="text-right">
                <div class="text-sm font-medium" 
                     [class]="attempt.isPassed ? 'text-green-600' : 'text-red-600'">
                  {{ attempt.percentage }}%
                </div>
                <div class="text-xs text-gray-500">
                  {{ attempt.isPassed ? 'Passed' : 'Failed' }}
                </div>
              </div>
            </div>
          </div>
          <div *ngIf="quizAttempts.length === 0" class="text-center py-8 text-gray-500">
            <p>No quiz attempts yet.</p>
          </div>
        </div>
      </div>

      <!-- Quick Actions -->
      <div class="card">
        <h3 class="text-lg font-medium text-gray-900 mb-4">Quick Actions</h3>
        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          <a routerLink="/courses" 
             class="flex items-center justify-center p-4 bg-primary-50 rounded-lg hover:bg-primary-100 transition-colors">
            <div class="text-center">
              <div class="w-8 h-8 bg-primary-600 rounded-md flex items-center justify-center mx-auto mb-2">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.746 0 3.332.477 4.5 1.253v13C19.832 18.477 18.246 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"></path>
                </svg>
              </div>
              <span class="text-sm font-medium text-primary-700">Browse Courses</span>
            </div>
          </a>

          <a routerLink="/my-courses" 
             class="flex items-center justify-center p-4 bg-green-50 rounded-lg hover:bg-green-100 transition-colors">
            <div class="text-center">
              <div class="w-8 h-8 bg-green-600 rounded-md flex items-center justify-center mx-auto mb-2">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path>
                </svg>
              </div>
              <span class="text-sm font-medium text-green-700">My Courses</span>
            </div>
          </a>

          <a routerLink="/quizzes" 
             class="flex items-center justify-center p-4 bg-yellow-50 rounded-lg hover:bg-yellow-100 transition-colors">
            <div class="text-center">
              <div class="w-8 h-8 bg-yellow-600 rounded-md flex items-center justify-center mx-auto mb-2">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v10a2 2 0 002 2h8a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-3 7h3m-3 4h3m-6-4h.01M9 16h.01"></path>
                </svg>
              </div>
              <span class="text-sm font-medium text-yellow-700">Take Quiz</span>
            </div>
          </a>

          <a routerLink="/chat" 
             class="flex items-center justify-center p-4 bg-purple-50 rounded-lg hover:bg-purple-100 transition-colors">
            <div class="text-center">
              <div class="w-8 h-8 bg-purple-600 rounded-md flex items-center justify-center mx-auto mb-2">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z"></path>
                </svg>
              </div>
              <span class="text-sm font-medium text-purple-700">AI Assistant</span>
            </div>
          </a>
        </div>
      </div>
    </div>
  `
})
export class DashboardComponent implements OnInit {
  currentUser: User | null = null;
  enrolledCourses: Course[] = [];
  completedCourses: Course[] = [];
  quizAttempts: QuizAttempt[] = [];
  certificates: Certificate[] = [];

  constructor(
    private courseService: CourseService,
    private quizService: QuizService,
    private certificateService: CertificateService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.currentUser = this.authService.getCurrentUser();
    this.loadDashboardData();
  }

  loadDashboardData(): void {
    // Load enrolled courses
    this.courseService.getMyCourses().subscribe(courses => {
      this.enrolledCourses = courses;
      this.completedCourses = courses.filter(course => course.isCompleted);
    });

    // Load quiz attempts
    this.quizService.getMyQuizAttempts().subscribe(attempts => {
      this.quizAttempts = attempts.slice(0, 5); // Show only recent 5 attempts
    });

    // Load certificates (only for trainees)
    if (this.isTrainee()) {
      this.certificateService.getMyCertificates().subscribe(certs => {
        this.certificates = certs;
      });
    }
  }

  isTrainee(): boolean {
    return this.authService.isTrainee();
  }
}
