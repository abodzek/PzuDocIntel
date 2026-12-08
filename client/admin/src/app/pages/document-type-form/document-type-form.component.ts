import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { DocumentTypeService } from '../../services/document-type.service';

const DEFAULT_SCHEMA = `{
  "$schema": "https://json-schema.org/draft/2020-12/schema",
  "type": "object",
  "title": "ExtractedMetadata",
  "properties": {
    "documentNumber": { "type": "string", "description": "Numer dokumentu" },
    "issueDate": { "type": "string", "format": "date" }
  },
  "required": ["documentNumber"],
  "additionalProperties": false
}`;

@Component({
  selector: 'app-document-type-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './document-type-form.component.html',
  styleUrl: './document-type-form.component.scss',
})
export class DocumentTypeFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(DocumentTypeService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly isCreate = signal(true);
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);
  readonly schemaError = signal<string | null>(null);
  private documentTypeId: string | null = null;

  readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(64)]],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    description: [''],
    classificationHints: [''],
    isActive: [true],
    schemaJson: [DEFAULT_SCHEMA, Validators.required],
    schemaNotes: [''],
    createNewVersion: [true],
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id || id === 'new') {
      this.isCreate.set(true);
      return;
    }

    this.isCreate.set(false);
    this.documentTypeId = id;
    this.form.controls.code.disable();

    this.api.get(id).subscribe({
      next: (detail) => {
        const current = detail.schemas.find((s) => s.isCurrent) ?? detail.schemas[0];
        this.form.patchValue({
          code: detail.code,
          name: detail.name,
          description: detail.description ?? '',
          classificationHints: detail.classificationHints ?? '',
          isActive: detail.isActive,
          schemaJson: current?.schemaJson ?? DEFAULT_SCHEMA,
          schemaNotes: current?.notes ?? '',
          createNewVersion: true,
        });
      },
      error: () => this.error.set('Nie znaleziono typu dokumentu.'),
    });
  }

  formatSchema(): void {
    this.schemaError.set(null);
    try {
      const parsed = JSON.parse(this.form.controls.schemaJson.value);
      this.form.controls.schemaJson.setValue(JSON.stringify(parsed, null, 2));
    } catch {
      this.schemaError.set('Niepoprawny JSON — nie można sformatować.');
    }
  }

  save(): void {
    this.error.set(null);
    this.schemaError.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    try {
      JSON.parse(this.form.controls.schemaJson.value);
    } catch {
      this.schemaError.set('Schemat musi być poprawnym JSON-em.');
      return;
    }

    this.saving.set(true);
    const value = this.form.getRawValue();

    if (this.isCreate()) {
      this.api
        .create({
          code: value.code,
          name: value.name,
          description: value.description || null,
          classificationHints: value.classificationHints || null,
          schemaJson: value.schemaJson,
        })
        .subscribe({
          next: (created) => {
            this.saving.set(false);
            void this.router.navigate(['/document-types', created.id]);
          },
          error: (err) => {
            this.saving.set(false);
            this.error.set(err?.error?.message ?? 'Zapis nie powiódł się.');
          },
        });
      return;
    }

    if (!this.documentTypeId) {
      return;
    }

    const id = this.documentTypeId;
    this.api
      .update(id, {
        name: value.name,
        description: value.description || null,
        classificationHints: value.classificationHints || null,
        isActive: value.isActive,
      })
      .subscribe({
        next: () => {
          this.api
            .saveSchema(id, {
              schemaJson: value.schemaJson,
              notes: value.schemaNotes || null,
              createNewVersion: value.createNewVersion,
            })
            .subscribe({
              next: () => {
                this.saving.set(false);
                this.error.set(null);
              },
              error: (err) => {
                this.saving.set(false);
                this.error.set(err?.error?.message ?? 'Zapis schematu nie powiódł się.');
              },
            });
        },
        error: (err) => {
          this.saving.set(false);
          this.error.set(err?.error?.message ?? 'Zapis nie powiódł się.');
        },
      });
  }

  remove(): void {
    if (!this.documentTypeId || !confirm('Usunąć ten typ dokumentu?')) {
      return;
    }

    this.api.delete(this.documentTypeId).subscribe({
      next: () => void this.router.navigate(['/document-types']),
      error: () => this.error.set('Nie udało się usunąć typu dokumentu.'),
    });
  }
}
