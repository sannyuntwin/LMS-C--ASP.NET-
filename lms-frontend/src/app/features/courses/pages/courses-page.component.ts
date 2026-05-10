import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';
import { CourseStatus, CourseSummary } from '../models/course-summary.model';
import { CoursesFacadeService } from '../services/courses-facade.service';

@Component({
  selector: 'app-courses-page',
  imports: [ReactiveFormsModule, RouterLink, PageHeaderComponent, UiCardComponent],
  templateUrl: './courses-page.component.html',
  styleUrl: './courses-page.component.scss'
})
export class CoursesPageComponent {
  private readonly formBuilder = inject(FormBuilder);
  private readonly coursesFacade = inject(CoursesFacadeService);

  readonly statuses: Array<'' | CourseStatus> = ['', 'Draft', 'Published', 'Archived'];
  readonly pageSize = 3;
  pageNumber = 1;
  totalItems = 0;
  courses: CourseSummary[] = [];

  readonly filterForm = this.formBuilder.group({
    search: [''],
    status: ['' as '' | CourseStatus]
  });

  constructor() {
    this.loadPage();
  }

  onApplyFilters(): void {
    this.pageNumber = 1;
    this.loadPage();
  }

  onClearFilters(): void {
    this.filterForm.reset({ search: '', status: '' });
    this.pageNumber = 1;
    this.loadPage();
  }

  nextPage(): void {
    const next = this.pageNumber + 1;
    if (next > this.totalPages) {
      return;
    }
    this.pageNumber = next;
    this.loadPage();
  }

  previousPage(): void {
    const previous = this.pageNumber - 1;
    if (previous < 1) {
      return;
    }
    this.pageNumber = previous;
    this.loadPage();
  }

  get totalPages(): number {
    const pages = Math.ceil(this.totalItems / this.pageSize);
    return Math.max(1, pages);
  }

  private loadPage(): void {
    const formValue = this.filterForm.getRawValue();

    this.coursesFacade
      .getCourses({
        search: formValue.search ?? '',
        status: formValue.status ?? '',
        pageNumber: this.pageNumber,
        pageSize: this.pageSize
      })
      .subscribe((result) => {
        this.courses = result.data.items;
        this.totalItems = result.data.totalCount;
      });
  }
}
