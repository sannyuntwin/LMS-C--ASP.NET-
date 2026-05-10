import { Routes } from '@angular/router';
import { CourseDetailPageComponent } from './features/courses/pages/course-detail-page.component';
import { CoursesPageComponent } from './features/courses/pages/courses-page.component';
import { MyCoursesPageComponent } from './features/courses/pages/my-courses-page.component';
import { DashboardPageComponent } from './features/dashboard/pages/dashboard-page.component';
import { SettingsPageComponent } from './features/settings/pages/settings-page.component';
import { UsersPageComponent } from './features/users/pages/users-page.component';
import { ShellComponent } from './layout/shell/shell.component';

export const routes: Routes = [
  {
    path: '',
    component: ShellComponent,
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', component: DashboardPageComponent, title: 'Dashboard' },
      { path: 'courses', component: CoursesPageComponent, title: 'Courses' },
      { path: 'courses/:id', component: CourseDetailPageComponent, title: 'Course Detail' },
      { path: 'my-courses', component: MyCoursesPageComponent, title: 'My Courses' },
      { path: 'users', component: UsersPageComponent, title: 'Users' },
      { path: 'settings', component: SettingsPageComponent, title: 'Settings' }
    ]
  },
  { path: '**', redirectTo: '' }
];
