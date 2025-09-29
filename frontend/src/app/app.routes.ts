import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: '/dashboard',
    pathMatch: 'full'
  },
  {
    path: 'login',
    loadComponent: () => import('./components/auth/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    loadComponent: () => import('./components/auth/register.component').then(m => m.RegisterComponent)
  },
  {
    path: 'dashboard',
    loadComponent: () => import('./components/dashboard/dashboard.component').then(m => m.DashboardComponent),
    canActivate: [authGuard]
  },
  {
    path: 'courses',
    loadComponent: () => import('./components/courses/course-list.component').then(m => m.CourseListComponent),
    canActivate: [authGuard]
  },
  {
    path: 'courses/:id',
    loadComponent: () => import('./components/courses/course-detail.component').then(m => m.CourseDetailComponent),
    canActivate: [authGuard]
  },
  {
    path: 'my-courses',
    loadComponent: () => import('./components/courses/my-courses.component').then(m => m.MyCoursesComponent),
    canActivate: [authGuard]
  },
  {
    path: 'quizzes',
    loadComponent: () => import('./components/quizzes/quiz-list.component').then(m => m.QuizListComponent),
    canActivate: [authGuard]
  },
  {
    path: 'quizzes/:id',
    loadComponent: () => import('./components/quizzes/quiz-detail.component').then(m => m.QuizDetailComponent),
    canActivate: [authGuard]
  },
  {
    path: 'certificates',
    loadComponent: () => import('./components/certificates/certificate-list.component').then(m => m.CertificateListComponent),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Trainee'] }
  },
  {
    path: 'admin',
    loadComponent: () => import('./components/admin/admin-dashboard.component').then(m => m.AdminDashboardComponent),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin'] }
  },
  {
    path: 'trainer',
    loadComponent: () => import('./components/trainer/trainer-dashboard.component').then(m => m.TrainerDashboardComponent),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Trainer'] }
  },
  {
    path: 'chat',
    loadComponent: () => import('./components/chat/chat.component').then(m => m.ChatComponent),
    canActivate: [authGuard]
  },
  {
    path: '**',
    loadComponent: () => import('./components/not-found/not-found.component').then(m => m.NotFoundComponent)
  }
];
