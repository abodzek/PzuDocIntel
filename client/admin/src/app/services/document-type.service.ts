import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import {
  CreateDocumentTypeRequest,
  DocumentTypeDetail,
  DocumentTypeListItem,
  ImportDocumentTypeRequest,
  SaveSchemaRequest,
  SchemaImportPreview,
  SchemaImportPreviewRequest,
  UpdateDocumentTypeRequest,
} from '../models/document-type';
import { WorkspaceContextService } from './workspace-context.service';

@Injectable({ providedIn: 'root' })
export class DocumentTypeService {
  private readonly http = inject(HttpClient);
  private readonly workspace = inject(WorkspaceContextService);

  private baseUrl(): string {
    const projectId = this.workspace.projectId();
    if (!projectId) {
      throw new Error('Brak wybranego projektu.');
    }
    return `/api/projects/${projectId}/document-types`;
  }

  list() {
    return this.http.get<DocumentTypeListItem[]>(this.baseUrl());
  }

  get(id: string) {
    return this.http.get<DocumentTypeDetail>(`${this.baseUrl()}/${id}`);
  }

  create(request: CreateDocumentTypeRequest) {
    return this.http.post<DocumentTypeDetail>(this.baseUrl(), request);
  }

  previewImport(request: SchemaImportPreviewRequest) {
    return this.http.post<SchemaImportPreview>(`${this.baseUrl()}/import/preview`, request);
  }

  import(request: ImportDocumentTypeRequest) {
    return this.http.post<DocumentTypeDetail>(`${this.baseUrl()}/import`, request);
  }

  update(id: string, request: UpdateDocumentTypeRequest) {
    return this.http.put<DocumentTypeDetail>(`${this.baseUrl()}/${id}`, request);
  }

  saveSchema(id: string, request: SaveSchemaRequest) {
    return this.http.post<DocumentTypeDetail>(`${this.baseUrl()}/${id}/schemas`, request);
  }

  delete(id: string) {
    return this.http.delete<void>(`${this.baseUrl()}/${id}`);
  }
}
