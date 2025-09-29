import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <header class="bg-white shadow-sm border-b border-gray-200">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="flex justify-between items-center h-16">
          <div class="flex items-center">
            <h1 class="text-xl font-bold text-gray-900">Learning Management System</h1>
          </div>
          
          <div class="flex items-center space-x-4" *ngIf="currentUser">
            <span class="text-sm text-gray-700">
              Welcome, {{ currentUser.firstName }} {{ currentUser.lastName }}
            </span>
            <span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium"
                  [class]="getRoleBadgeClass(currentUser.role)">
              {{ currentUser.role }}
            </span>
            <button (click)="logout()" 
                    class="text-gray-500 hover:text-gray-700 text-sm font-medium">
              Logout
            </button>
          </div>
          
          <div class="flex items-center" *ngIf="!currentUser">
            <a routerLink="/login" 
               class="text-gray-700 hover:text-gray-900 px-3 py-2 rounded-md text-sm font-medium">
              Login
            </a>
            <a routerLink="/register" 
               class="bg-primary-600 hover:bg-primary-700 text-white px-3 py-2 rounded-md text-sm font-medium">
              Register
            </a>
          </div>
        </div>
      </div>
    </header>
  `
})
export class HeaderComponent {
  currentUser: User | null = null;

  constructor(private authService: AuthService) {
    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
    });
  }

  logout(): void {
    this.authService.logout();
  }

  getRoleBadgeClass(role: string): string {
    switch (role) {
      case 'Admin':
        return 'bg-red-100 text-red-800';
      case 'Trainer':
        return 'bg-blue-100 text-blue-800';
      case 'Trainee':
        return 'bg-green-100 text-green-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  }
}
