import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { CourseService } from '../../services/course.service';
import { Course } from '../../models/course.model';

@Component({
  selector: 'app-my-courses',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="space-y-6">
      <div class="flex justify-between items-center">
        <div>
          <h1 class="text-2xl font-bold text-gray-900">My Courses</h1>
          <p class="mt-1 text-sm text-gray-600">Continue your learning journey</p>
        </div>
        <a routerLink="/courses" class="btn-primary">
          Browse All Courses
        </a>
      </div>

      <div class="grid grid-cols-1 gap-6" *ngIf="courses.length > 0">
        <div *ngFor="let course of courses" 
             class="card hover:shadow-md transition-shadow">
          <div class="flex flex-col lg:flex-row lg:items-center">
            <div class="lg:w-1/4 mb-4 lg:mb-0">
              <img *ngIf="course.thumbnailUrl" 
                   [src]="course.thumbnailUrl" 
                   [alt]="course.title"
                   class="w-full h-32 lg:h-24 object-cover rounded-lg">
              <div *ngIf="!course.thumbnailUrl" 
                   class="w-full h-32 lg:h-24 bg-gradient-to-r from-primary-400 to-primary-600 rounded-lg flex items-center justify-center">
                <svg class="w-8 h-8 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.746 0 3.332.477 4.5 1.253v13C19.832 18.477 18.246 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"></path>
                </svg>
              </div>
            </div>
            
            <div class="lg:w-3/4 lg:pl-6">
              <div class="flex flex-col lg:flex-row lg:items-center lg:justify-between">
                <div class="flex-1">
                  <h3 class="text-lg font-semibold text-gray-900 mb-2">{{ course.title }}</h3>
                  <p class="text-gray-600 text-sm mb-3">{{ course.description }}</p>
                  
                  <div class="flex items-center space-x-4 text-sm text-gray-500 mb-3">
                    <div class="flex items-center">
                      <svg class="w-4 h-4 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"></path>
                      </svg>
                      {{ course.duration }} min
                    </div>
                    <div class="flex items-center">
                      <svg class="w-4 h-4 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"></path>
                      </svg>
                      {{ course.trainerName }}
                    </div>
                  </div>

                  <!-- Progress Bar -->
                  <div class="mb-3">
                    <div class="flex justify-between text-sm text-gray-600 mb-1">
                      <span>Progress</span>
                      <span>{{ course.progressPercentage }}%</span>
                    </div>
                    <div class="w-full bg-gray-200 rounded-full h-2">
                      <div class="bg-primary-600 h-2 rounded-full transition-all duration-300" 
                           [style.width.%]="course.progressPercentage"></div>
                    </div>
                  </div>
                </div>

                <div class="flex flex-col sm:flex-row gap-2 lg:ml-6">
                  <a [routerLink]="['/courses', course.id]" 
                     class="btn-primary text-center">
                    {{ course.isCompleted ? 'View Course' : 'Continue Learning' }}
                  </a>
                  <span *ngIf="course.isCompleted" 
                        class="inline-flex items-center justify-center px-3 py-2 border border-green-300 rounded-md text-sm font-medium text-green-700 bg-green-50">
                    <svg class="w-4 h-4 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"></path>
                    </svg>
                    Completed
                  </span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div *ngIf="courses.length === 0 && !isLoading" class="text-center py-12">
        <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.746 0 3.332.477 4.5 1.253v13C19.832 18.477 18.246 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"></path>
        </svg>
        <h3 class="mt-2 text-sm font-medium text-gray-900">No enrolled courses</h3>
        <p class="mt-1 text-sm text-gray-500">Get started by enrolling in your first course.</p>
        <div class="mt-6">
          <a routerLink="/courses" class="btn-primary">
            Browse Courses
          </a>
        </div>
      </div>

      <div *ngIf="isLoading" class="space-y-6">
        <div *ngFor="let i of [1,2,3]" class="card animate-pulse">
          <div class="flex flex-col lg:flex-row lg:items-center">
            <div class="lg:w-1/4 mb-4 lg:mb-0">
              <div class="w-full h-32 lg:h-24 bg-gray-200 rounded-lg"></div>
            </div>
            <div class="lg:w-3/4 lg:pl-6">
              <div class="h-4 bg-gray-200 rounded w-3/4 mb-2"></div>
              <div class="h-3 bg-gray-200 rounded w-full mb-1"></div>
              <div class="h-3 bg-gray-200 rounded w-2/3 mb-4"></div>
              <div class="h-2 bg-gray-200 rounded w-full"></div>
            </div>
          </div>
        </div>
      </div>
    </div>
  `
})
export class MyCoursesComponent implements OnInit {
  courses: Course[] = [];
  isLoading = true;

  constructor(private courseService: CourseService) {}

  ngOnInit(): void {
    this.loadMyCourses();
  }

  loadMyCourses(): void {
    this.courseService.getMyCourses().subscribe({
      next: (courses) => {
        this.courses = courses;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading my courses:', error);
        this.isLoading = false;
      }
    });
  }
}
