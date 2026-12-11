import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { SessionService } from '../../services/session.service';
import { WorkspaceContextService } from '../../services/workspace-context.service';

@Component({
  selector: 'app-project-admin',
  standalone: true,
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './project-admin.component.html',
  styleUrl: './project-admin.component.scss',
})
export class ProjectAdminComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly sessionApi = inject(SessionService);
  readonly workspace = inject(WorkspaceContextService);

  readonly saving = signal(false);
  readonly error = signal<string | null>(null);
  readonly createdMessage = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(64)]],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    description: [''],
  });

  ngOnInit(): void {
    // Projects come from workspace session.
  }

  create(): void {
    this.error.set(null);
    this.createdMessage.set(null);
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.saving.set(true);
    this.sessionApi
      .createProject({
        code: value.code,
        name: value.name,
        description: value.description || null,
      })
      .subscribe({
        next: async (created) => {
          this.saving.set(false);
          this.form.reset({ code: '', name: '', description: '' });
          await this.workspace.refreshProjects();
          this.workspace.selectProject(created.id);
          this.createdMessage.set(`Utworzono projekt ${created.code}.`);
        },
        error: (err) => {
          this.saving.set(false);
          this.error.set(err?.error?.message ?? 'Nie udało się utworzyć projektu.');
        },
      });
  }
}
