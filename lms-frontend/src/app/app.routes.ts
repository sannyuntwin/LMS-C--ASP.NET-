import { Routes } from '@angular/router';
import { authGuard } from './features/auth/guards/auth.guard';
import { instructorGuard } from './features/auth/guards/instructor.guard';
import { CourseDetailPageComponent } from './features/courses/pages/course-detail-page.component';
import { CoursesPageComponent } from './features/courses/pages/courses-page.component';
import { InstructorCreateCoursePageComponent } from './features/courses/pages/instructor-create-course-page.component';
import { InstructorCreateLessonPageComponent } from './features/courses/pages/instructor-create-lesson-page.component';
import { InstructorCoursesPageComponent } from './features/courses/pages/instructor-courses-page.component';
import { LessonDetailPageComponent } from './features/courses/pages/lesson-detail-page.component';
import { MyCoursesPageComponent } from './features/courses/pages/my-courses-page.component';
import { DashboardPageComponent } from './features/dashboard/pages/dashboard-page.component';
import { SettingsPageComponent } from './features/settings/pages/settings-page.component';
import { UsersPageComponent } from './features/users/pages/users-page.component';
import { LoginPageComponent } from './features/auth/pages/login-page.component';
import { RegisterPageComponent } from './features/auth/pages/register-page.component';
import { ShellComponent } from './layout/shell/shell.component';

export const routes: Routes = [
  { path: 'login', component: LoginPageComponent, title: 'Login' },
  { path: 'register', component: RegisterPageComponent, title: 'Register' },
  {
    path: '',
    component: ShellComponent,
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', component: DashboardPageComponent, title: 'Dashboard', canActivate: [authGuard] },
      { path: 'courses', component: CoursesPageComponent, title: 'Courses' },
      { path: 'courses/:id', component: CourseDetailPageComponent, title: 'Course Detail' },
      { path: 'courses/:courseId/lessons/:lessonId', component: LessonDetailPageComponent, title: 'Lesson Detail', canActivate: [authGuard] },
      { path: 'my-courses', component: MyCoursesPageComponent, title: 'My Courses', canActivate: [authGuard] },
      { path: 'instructor/courses', component: InstructorCoursesPageComponent, title: 'My Courses', canActivate: [authGuard, instructorGuard] },
      { path: 'instructor/courses/create', component: InstructorCreateCoursePageComponent, title: 'Create Course', canActivate: [authGuard, instructorGuard] },
      { path: 'instructor/courses/:courseId/lessons/create', component: InstructorCreateLessonPageComponent, title: 'Create Lesson', canActivate: [authGuard, instructorGuard] },
      { path: 'users', component: UsersPageComponent, title: 'Users', canActivate: [authGuard] },
      { path: 'settings', component: SettingsPageComponent, title: 'Settings', canActivate: [authGuard] }
    ]
  },
  { path: '**', redirectTo: '' }
];
