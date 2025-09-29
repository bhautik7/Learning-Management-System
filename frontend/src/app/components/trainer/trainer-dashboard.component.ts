import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-trainer-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="card">
      <h1 class="text-2xl font-bold text-gray-900 mb-4">Trainer Dashboard</h1>
      <p class="text-gray-600">Trainer dashboard component - Coming soon!</p>
    </div>
  `
})
export class TrainerDashboardComponent {}
