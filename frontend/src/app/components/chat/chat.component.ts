import { Component, OnInit, ViewChild, ElementRef, AfterViewChecked } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ChatService } from '../../services/chat.service';
import { CourseService } from '../../services/course.service';
import { ChatRequest, ChatResponse } from '../../models/chat.model';
import { Course } from '../../models/course.model';

interface ChatMessage {
  id: string;
  content: string;
  isUser: boolean;
  timestamp: Date;
  isLoading?: boolean;
}

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="max-w-4xl mx-auto">
      <div class="card">
        <div class="flex items-center justify-between mb-6">
          <h1 class="text-2xl font-bold text-gray-900">AI Learning Assistant</h1>
          <div class="flex items-center space-x-2">
            <div class="w-2 h-2 bg-green-500 rounded-full"></div>
            <span class="text-sm text-gray-500">Online</span>
          </div>
        </div>

        <!-- Course Context Selection -->
        <div class="mb-4 p-4 bg-blue-50 rounded-lg">
          <label class="block text-sm font-medium text-gray-700 mb-2">Course Context (Optional)</label>
          <select [(ngModel)]="selectedCourseId" 
                  class="block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-primary-500 focus:border-primary-500 sm:text-sm">
            <option value="">No specific course</option>
            <option *ngFor="let course of courses" [value]="course.id">{{ course.title }}</option>
          </select>
          <p class="mt-1 text-xs text-gray-500">Select a course to provide context for more relevant responses</p>
        </div>

        <!-- Chat Messages -->
        <div #chatContainer class="h-96 overflow-y-auto border border-gray-200 rounded-lg p-4 bg-gray-50 mb-4">
          <div *ngIf="messages.length === 0" class="text-center text-gray-500 py-8">
            <div class="w-16 h-16 bg-primary-100 rounded-full flex items-center justify-center mx-auto mb-4">
              <svg class="w-8 h-8 text-primary-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z"></path>
              </svg>
            </div>
            <p class="text-lg font-medium">Welcome to AI Learning Assistant!</p>
            <p class="text-sm">I'm here to help you with your learning journey. Ask me anything about courses, concepts, or get summaries!</p>
          </div>

          <div *ngFor="let message of messages" class="mb-4">
            <div class="flex" [class.justify-end]="message.isUser">
              <div class="max-w-xs lg:max-w-md px-4 py-2 rounded-lg"
                   [class]="message.isUser ? 'bg-primary-600 text-white' : 'bg-white border border-gray-200'">
                <div class="flex items-start">
                  <div class="flex-shrink-0 mr-2" *ngIf="!message.isUser">
                    <div class="w-6 h-6 bg-primary-600 rounded-full flex items-center justify-center">
                      <svg class="w-4 h-4 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9.75 17L9 20l-1 1h8l-1-1-.75-3M3 13h18M5 17h14a2 2 0 002-2V5a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"></path>
                      </svg>
                    </div>
                  </div>
                  <div class="flex-1">
                    <div class="text-sm" [innerHTML]="formatMessage(message.content)"></div>
                    <div class="text-xs mt-1 opacity-75">{{ message.timestamp | date:'short' }}</div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <div *ngIf="isLoading" class="flex justify-start mb-4">
            <div class="bg-white border border-gray-200 rounded-lg px-4 py-2">
              <div class="flex items-center">
                <div class="w-6 h-6 bg-primary-600 rounded-full flex items-center justify-center mr-2">
                  <svg class="w-4 h-4 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9.75 17L9 20l-1 1h8l-1-1-.75-3M3 13h18M5 17h14a2 2 0 002-2V5a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"></path>
                  </svg>
                </div>
                <div class="flex space-x-1">
                  <div class="w-2 h-2 bg-gray-400 rounded-full animate-bounce"></div>
                  <div class="w-2 h-2 bg-gray-400 rounded-full animate-bounce" style="animation-delay: 0.1s"></div>
                  <div class="w-2 h-2 bg-gray-400 rounded-full animate-bounce" style="animation-delay: 0.2s"></div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Message Input -->
        <div class="flex space-x-2">
          <input type="text" 
                 [(ngModel)]="messageInput" 
                 (keydown.enter)="sendMessage()"
                 placeholder="Ask me anything about your courses..."
                 class="flex-1 px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-primary-500 focus:border-primary-500 sm:text-sm"
                 [disabled]="isLoading">
          <button (click)="sendMessage()" 
                  [disabled]="!messageInput.trim() || isLoading"
                  class="btn-primary disabled:opacity-50 disabled:cursor-not-allowed">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 19l9 2-9-18-9 18 9-2zm0 0v-8"></path>
            </svg>
          </button>
        </div>

        <!-- Quick Actions -->
        <div class="mt-4">
          <p class="text-sm text-gray-600 mb-2">Quick actions:</p>
          <div class="flex flex-wrap gap-2">
            <button (click)="askQuickQuestion('Summarize my enrolled courses')" 
                    class="px-3 py-1 text-xs bg-gray-100 hover:bg-gray-200 text-gray-700 rounded-full transition-colors">
              Summarize courses
            </button>
            <button (click)="askQuickQuestion('Help me understand JavaScript concepts')" 
                    class="px-3 py-1 text-xs bg-gray-100 hover:bg-gray-200 text-gray-700 rounded-full transition-colors">
              JavaScript help
            </button>
            <button (click)="askQuickQuestion('Generate practice questions for React')" 
                    class="px-3 py-1 text-xs bg-gray-100 hover:bg-gray-200 text-gray-700 rounded-full transition-colors">
              Practice questions
            </button>
            <button (click)="askQuickQuestion('Explain web development best practices')" 
                    class="px-3 py-1 text-xs bg-gray-100 hover:bg-gray-200 text-gray-700 rounded-full transition-colors">
              Best practices
            </button>
          </div>
        </div>
      </div>
    </div>
  `
})
export class ChatComponent implements OnInit, AfterViewChecked {
  @ViewChild('chatContainer') chatContainer!: ElementRef;

  messages: ChatMessage[] = [];
  messageInput = '';
  isLoading = false;
  courses: Course[] = [];
  selectedCourseId: string = '';

  constructor(
    private chatService: ChatService,
    private courseService: CourseService
  ) {}

  ngOnInit(): void {
    this.loadCourses();
    this.addWelcomeMessage();
  }

  ngAfterViewChecked(): void {
    this.scrollToBottom();
  }

  loadCourses(): void {
    this.courseService.getMyCourses().subscribe(courses => {
      this.courses = courses;
    });
  }

  addWelcomeMessage(): void {
    const welcomeMessage: ChatMessage = {
      id: 'welcome',
      content: 'Hello! I\'m your AI Learning Assistant. I can help you with:\n\n• Course summaries and explanations\n• Concept clarifications\n• Practice questions\n• Learning strategies\n• General questions about your courses\n\nHow can I assist you today?',
      isUser: false,
      timestamp: new Date()
    };
    this.messages.push(welcomeMessage);
  }

  sendMessage(): void {
    if (!this.messageInput.trim() || this.isLoading) return;

    const userMessage: ChatMessage = {
      id: Date.now().toString(),
      content: this.messageInput,
      isUser: true,
      timestamp: new Date()
    };

    this.messages.push(userMessage);
    const messageContent = this.messageInput;
    this.messageInput = '';
    this.isLoading = true;

    const chatRequest: ChatRequest = {
      message: messageContent,
      courseId: this.selectedCourseId ? parseInt(this.selectedCourseId) : undefined
    };

    this.chatService.sendMessage(chatRequest).subscribe({
      next: (response: ChatResponse) => {
        this.isLoading = false;
        if (response.isSuccess) {
          const aiMessage: ChatMessage = {
            id: Date.now().toString(),
            content: response.response,
            isUser: false,
            timestamp: new Date()
          };
          this.messages.push(aiMessage);
        } else {
          this.addErrorMessage(response.errorMessage || 'Sorry, I encountered an error. Please try again.');
        }
      },
      error: (error) => {
        this.isLoading = false;
        this.addErrorMessage('Sorry, I\'m having trouble connecting. Please check your internet connection and try again.');
      }
    });
  }

  askQuickQuestion(question: string): void {
    this.messageInput = question;
    this.sendMessage();
  }

  addErrorMessage(errorMessage: string): void {
    const errorMsg: ChatMessage = {
      id: Date.now().toString(),
      content: `⚠️ ${errorMessage}`,
      isUser: false,
      timestamp: new Date()
    };
    this.messages.push(errorMsg);
  }

  formatMessage(content: string): string {
    // Convert line breaks to HTML breaks
    return content.replace(/\n/g, '<br>');
  }

  scrollToBottom(): void {
    try {
      if (this.chatContainer) {
        this.chatContainer.nativeElement.scrollTop = this.chatContainer.nativeElement.scrollHeight;
      }
    } catch (err) {
      // Ignore scroll errors
    }
  }
}
