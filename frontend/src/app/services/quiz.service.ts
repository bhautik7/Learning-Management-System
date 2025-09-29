import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Quiz, CreateQuiz, QuizAttempt, SubmitQuiz } from '../models/quiz.model';

@Injectable({
  providedIn: 'root'
})
export class QuizService {
  private apiUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient) { }

  getQuizzesByCourse(courseId: number): Observable<Quiz[]> {
    return this.http.get<Quiz[]>(`${this.apiUrl}/quizzes/course/${courseId}`);
  }

  getQuizById(id: number): Observable<Quiz> {
    return this.http.get<Quiz>(`${this.apiUrl}/quizzes/${id}`);
  }

  createQuiz(courseId: number, quiz: CreateQuiz): Observable<Quiz> {
    return this.http.post<Quiz>(`${this.apiUrl}/quizzes/course/${courseId}`, quiz);
  }

  updateQuiz(id: number, quiz: CreateQuiz): Observable<Quiz> {
    return this.http.put<Quiz>(`${this.apiUrl}/quizzes/${id}`, quiz);
  }

  deleteQuiz(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/quizzes/${id}`);
  }

  startQuiz(quizId: number): Observable<QuizAttempt> {
    return this.http.post<QuizAttempt>(`${this.apiUrl}/quizzes/${quizId}/start`, {});
  }

  submitQuiz(attemptId: number, submitQuiz: SubmitQuiz): Observable<QuizAttempt> {
    return this.http.post<QuizAttempt>(`${this.apiUrl}/quizzes/attempts/${attemptId}/submit`, submitQuiz);
  }

  getMyQuizAttempts(): Observable<QuizAttempt[]> {
    return this.http.get<QuizAttempt[]>(`${this.apiUrl}/quizzes/my-attempts`);
  }

  getQuizAttempts(quizId: number): Observable<QuizAttempt[]> {
    return this.http.get<QuizAttempt[]>(`${this.apiUrl}/quizzes/${quizId}/attempts`);
  }

  getQuizAttemptById(attemptId: number): Observable<QuizAttempt> {
    return this.http.get<QuizAttempt>(`${this.apiUrl}/quizzes/attempts/${attemptId}`);
  }
}
