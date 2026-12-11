import { Component, effect, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { DocumentTypeListItem } from '../../models/document-type';
import { DocumentTypeService } from '../../services/document-type.service';
import { WorkspaceContextService } from '../../services/workspace-context.service';

@Component({
  selector: 'app-document-type-list',
  standalone: true,
  imports: [RouterLink, DatePipe],
  templateUrl: './document-type-list.component.html',
  styleUrl: './document-type-list.component.scss',
})
export class DocumentTypeListComponent {
  private readonly api = inject(DocumentTypeService);
  private readonly workspace = inject(WorkspaceContextService);

  readonly items = signal<DocumentTypeListItem[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  constructor() {
    effect(() => {
      const projectId = this.workspace.projectId();
      if (projectId) {
        this.reload();
      }
    });
  }

  reload(): void {
    if (!this.workspace.projectId()) {
      this.items.set([]);
      this.loading.set(false);
      this.error.set('Wybierz projekt, aby zobaczyć typy dokumentów.');
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.api.list().subscribe({
      next: (items) => {
        this.items.set(items);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Nie udało się pobrać typów dokumentów. Sprawdź, czy API działa.');
        this.loading.set(false);
      },
    });
  }
}
