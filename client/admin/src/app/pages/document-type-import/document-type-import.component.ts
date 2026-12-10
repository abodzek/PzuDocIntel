import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { DocumentTypeService } from '../../services/document-type.service';

@Component({
  selector: 'app-document-type-import',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './document-type-import.component.html',
  styleUrl: './document-type-import.component.scss',
})
export class DocumentTypeImportComponent {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(DocumentTypeService);
  private readonly router = inject(Router);

  readonly step = signal<'source' | 'confirm'>('source');
  readonly parsing = signal(false);
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);
  readonly fileName = signal<string | null>(null);

  readonly sourceForm = this.fb.nonNullable.group({
    schemaJson: ['', Validators.required],
  });

  readonly confirmForm = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(64)]],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    description: [''],
    classificationHints: [''],
    schemaJson: ['', Validators.required],
  });

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) {
      return;
    }

    this.error.set(null);
    this.fileName.set(file.name);
    const reader = new FileReader();
    reader.onload = () => {
      const text = typeof reader.result === 'string' ? reader.result : '';
      this.sourceForm.controls.schemaJson.setValue(text);
    };
    reader.onerror = () => this.error.set('Nie udało się odczytać pliku.');
    reader.readAsText(file);
  }

  clearFile(fileInput: HTMLInputElement): void {
    fileInput.value = '';
    this.fileName.set(null);
  }

  parseSource(): void {
    this.error.set(null);
    const schemaJson = this.sourceForm.controls.schemaJson.value.trim();
    if (!schemaJson) {
      this.error.set('Wklej schemat JSON albo wybierz plik.');
      return;
    }

    this.parsing.set(true);
    this.api.previewImport({ schemaJson }).subscribe({
      next: (preview) => {
        this.confirmForm.patchValue({
          code: preview.suggestedCode,
          name: preview.suggestedName,
          description: preview.suggestedDescription ?? '',
          classificationHints: '',
          schemaJson: preview.schemaJson,
        });
        this.step.set('confirm');
        this.parsing.set(false);
      },
      error: (err) => {
        this.parsing.set(false);
        this.error.set(err?.error?.message ?? 'Schemat JSON jest niepoprawny.');
      },
    });
  }

  backToSource(): void {
    this.step.set('source');
    this.error.set(null);
  }

  formatSchema(): void {
    try {
      const parsed = JSON.parse(this.confirmForm.controls.schemaJson.value);
      this.confirmForm.controls.schemaJson.setValue(JSON.stringify(parsed, null, 2));
    } catch {
      this.error.set('Niepoprawny JSON — nie można sformatować.');
    }
  }

  import(): void {
    this.error.set(null);
    if (this.confirmForm.invalid) {
      this.confirmForm.markAllAsTouched();
      return;
    }

    const value = this.confirmForm.getRawValue();
    this.saving.set(true);
    this.api
      .import({
        schemaJson: value.schemaJson,
        code: value.code,
        name: value.name,
        description: value.description || null,
        classificationHints: value.classificationHints || null,
      })
      .subscribe({
        next: (created) => {
          this.saving.set(false);
          void this.router.navigate(['/document-types', created.id]);
        },
        error: (err) => {
          this.saving.set(false);
          this.error.set(err?.error?.message ?? 'Import nie powiódł się.');
        },
      });
  }
}
