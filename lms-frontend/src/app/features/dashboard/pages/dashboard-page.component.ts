import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../../core/services/api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { CoursesFacadeService } from '../../courses/services/courses-facade.service';
import { Observable, of } from 'rxjs';

interface DashboardStats {
  totalCourses: number;
  enrolledCourses: number;
  completedLessons: number;
  totalStudents: number;
  recentActivity: any[];
}

@Component({
  selector: 'app-dashboard-page',
  imports: [CommonModule, PageHeaderComponent, UiCardComponent],
  templateUrl: './dashboard-page.component.html',
  styleUrl: './dashboard-page.component.scss'
})
export class DashboardPageComponent implements OnInit {
  healthStatus = 'Checking API health...';
  dashboardStats$: Observable<DashboardStats> = of({
    totalCourses: 0,
    enrolledCourses: 0,
    completedLessons: 0,
    totalStudents: 0,
    recentActivity: []
  });
  isAdmin = false;
  isInstructor = false;
  isStudent = false;

  constructor(
    private readonly apiService: ApiService,
    private readonly coursesFacade: CoursesFacadeService
  ) {
    this.checkApiHealth();
    this.checkUserRole();
  }

  ngOnInit(): void {
    this.loadDashboardStats();
  }

  private checkApiHealth(): void {
    this.apiService.getHealth().subscribe({
      next: (result) => {
        this.healthStatus = `API status: ${result}`;
      },
      error: () => {
        this.healthStatus = 'API status: Unavailable';
      }
    });
  }

  private checkUserRole(): void {
    const userRole = localStorage.getItem('userRole');
    this.isAdmin = userRole === 'Admin';
    this.isInstructor = userRole === 'Instructor';
    this.isStudent = userRole === 'Student';
  }

  private loadDashboardStats(): void {
    if (this.isAdmin) {
      this.dashboardStats$ = this.coursesFacade.getAdminDashboardStats();
    } else if (this.isInstructor) {
      this.dashboardStats$ = this.coursesFacade.getInstructorDashboardStats();
    } else {
      this.dashboardStats$ = this.coursesFacade.getStudentDashboardStats();
    }
  }
}
