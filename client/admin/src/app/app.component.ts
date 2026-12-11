import { Component, OnInit, effect, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { WorkMode } from './models/project';
import { WorkspaceContextService } from './services/workspace-context.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
})
export class AppComponent implements OnInit {
  readonly workspace = inject(WorkspaceContextService);
  private readonly router = inject(Router);

  readonly WorkMode = WorkMode;

  constructor() {
    effect(() => {
      const mode = this.workspace.workMode();
      const url = this.router.url;
      if (!mode) {
        return;
      }

      if (mode === WorkMode.Verifier && url.startsWith('/document-types')) {
        void this.router.navigateByUrl('/review');
      } else if (mode === WorkMode.Designer && (url.startsWith('/review') || url.startsWith('/projects'))) {
        void this.router.navigateByUrl('/document-types');
      } else if (mode === WorkMode.Administrator && url.startsWith('/review')) {
        void this.router.navigateByUrl('/projects');
      }
    });
  }

  ngOnInit(): void {
    void this.workspace.init();
  }

  onProjectChange(event: Event): void {
    const select = event.target as HTMLSelectElement;
    this.workspace.selectProject(select.value);
  }

  setMode(mode: WorkMode): void {
    this.workspace.setWorkMode(mode);
  }

  modeLabel(mode: WorkMode): string {
    switch (mode) {
      case WorkMode.Administrator:
        return 'Administrator';
      case WorkMode.Designer:
        return 'Projektant';
      case WorkMode.Verifier:
        return 'Weryfikator';
    }
  }
}
