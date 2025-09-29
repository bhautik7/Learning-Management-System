import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Course, CreateCourse, CourseModule, CreateCourseModule, CourseEnrollment } from '../models/course.model';

@Injectable({
  providedIn: 'root'
})
export class CourseService {
  private apiUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient) { }

  getAllCourses(): Observable<Course[]> {
    return this.http.get<Course[]>(`${this.apiUrl}/courses`);
  }

  getCourseById(id: number): Observable<Course> {
    return this.http.get<Course>(`${this.apiUrl}/courses/${id}`);
  }

  getMyCourses(): Observable<Course[]> {
    return this.http.get<Course[]>(`${this.apiUrl}/courses/my-courses`);
  }

  getCoursesByTrainer(trainerId: number): Observable<Course[]> {
    return this.http.get<Course[]>(`${this.apiUrl}/courses/trainer/${trainerId}`);
  }

  createCourse(course: CreateCourse): Observable<Course> {
    return this.http.post<Course>(`${this.apiUrl}/courses`, course);
  }

  updateCourse(id: number, course: CreateCourse): Observable<Course> {
    return this.http.put<Course>(`${this.apiUrl}/courses/${id}`, course);
  }

  deleteCourse(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/courses/${id}`);
  }

  enrollInCourse(courseId: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/courses/${courseId}/enroll`, {});
  }

  unenrollFromCourse(courseId: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/courses/${courseId}/enroll`);
  }

  getCourseModules(courseId: number): Observable<CourseModule[]> {
    return this.http.get<CourseModule[]>(`${this.apiUrl}/courses/${courseId}/modules`);
  }

  createCourseModule(courseId: number, module: CreateCourseModule): Observable<CourseModule> {
    return this.http.post<CourseModule>(`${this.apiUrl}/courses/${courseId}/modules`, module);
  }

  updateCourseModule(moduleId: number, module: CreateCourseModule): Observable<CourseModule> {
    return this.http.put<CourseModule>(`${this.apiUrl}/courses/modules/${moduleId}`, module);
  }

  deleteCourseModule(moduleId: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/courses/modules/${moduleId}`);
  }

  updateModuleProgress(moduleId: number, isCompleted: boolean, timeSpent: number = 0): Observable<any> {
    return this.http.post(`${this.apiUrl}/courses/modules/${moduleId}/progress`, {
      isCompleted,
      timeSpent
    });
  }

  getCourseEnrollments(courseId: number): Observable<CourseEnrollment[]> {
    return this.http.get<CourseEnrollment[]>(`${this.apiUrl}/courses/${courseId}/enrollments`);
  }
}
