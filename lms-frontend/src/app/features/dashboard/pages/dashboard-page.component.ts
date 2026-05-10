import { Component } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { UiCardComponent } from '../../../shared/components/ui-card/ui-card.component';

@Component({
  selector: 'app-dashboard-page',
  imports: [PageHeaderComponent, UiCardComponent],
  templateUrl: './dashboard-page.component.html',
  styleUrl: './dashboard-page.component.scss'
})
export class DashboardPageComponent {
  healthStatus = 'Checking API health...';

  constructor(private readonly apiService: ApiService) {
    this.apiService.getHealth().subscribe({
      next: (result) => {
        this.healthStatus = `API status: ${result}`;
      },
      error: () => {
        this.healthStatus = 'API status: Unavailable';
      }
    });
  }
}
