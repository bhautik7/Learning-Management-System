import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-quiz-list',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="card">
      <h1 class="text-2xl font-bold text-gray-900 mb-4">Quiz List</h1>
      <p class="text-gray-600">Quiz list component - Coming soon!</p>
    </div>
  `
})
export class QuizListComponent {}
