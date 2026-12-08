import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { DocumentTypeListItem } from '../../models/document-type';
import { DocumentTypeService } from '../../services/document-type.service';

@Component({
  selector: 'app-document-type-list',
  standalone: true,
  imports: [RouterLink, DatePipe],
  templateUrl: './document-type-list.component.html',
  styleUrl: './document-type-list.component.scss',
})
export class DocumentTypeListComponent implements OnInit {
  private readonly api = inject(DocumentTypeService);

  readonly items = signal<DocumentTypeListItem[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.reload();
  }

  reload(): void {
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
