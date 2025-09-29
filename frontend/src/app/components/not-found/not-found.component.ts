import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-not-found',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="min-h-screen flex items-center justify-center bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
      <div class="max-w-md w-full space-y-8 text-center">
        <div>
          <h1 class="text-6xl font-bold text-primary-600">404</h1>
          <h2 class="mt-6 text-3xl font-extrabold text-gray-900">Page not found</h2>
          <p class="mt-2 text-sm text-gray-600">
            Sorry, we couldn't find the page you're looking for.
          </p>
        </div>
        <div>
          <a routerLink="/dashboard" class="btn-primary">
            Go back to Dashboard
          </a>
        </div>
      </div>
    </div>
  `
})
export class NotFoundComponent {}
