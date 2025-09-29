import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ChatRequest, ChatResponse, PracticeQuizRequest } from '../models/chat.model';

@Injectable({
  providedIn: 'root'
})
export class ChatService {
  private apiUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient) { }

  sendMessage(request: ChatRequest): Observable<ChatResponse> {
    return this.http.post<ChatResponse>(`${this.apiUrl}/chat/message`, request);
  }

  summarizeCourse(courseId: number): Observable<{ summary: string }> {
    return this.http.post<{ summary: string }>(`${this.apiUrl}/chat/summarize/course/${courseId}`, {});
  }

  summarizeModule(moduleId: number): Observable<{ summary: string }> {
    return this.http.post<{ summary: string }>(`${this.apiUrl}/chat/summarize/module/${moduleId}`, {});
  }

  generatePracticeQuiz(courseId: number, numberOfQuestions: number = 5): Observable<{ quiz: string }> {
    const request: PracticeQuizRequest = { numberOfQuestions };
    return this.http.post<{ quiz: string }>(`${this.apiUrl}/chat/practice-quiz/course/${courseId}`, request);
  }
}
