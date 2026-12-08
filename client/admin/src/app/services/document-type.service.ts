import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import {
  CreateDocumentTypeRequest,
  DocumentTypeDetail,
  DocumentTypeListItem,
  SaveSchemaRequest,
  UpdateDocumentTypeRequest,
} from '../models/document-type';

@Injectable({ providedIn: 'root' })
export class DocumentTypeService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/document-types';

  list() {
    return this.http.get<DocumentTypeListItem[]>(this.baseUrl);
  }

  get(id: string) {
    return this.http.get<DocumentTypeDetail>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateDocumentTypeRequest) {
    return this.http.post<DocumentTypeDetail>(this.baseUrl, request);
  }

  update(id: string, request: UpdateDocumentTypeRequest) {
    return this.http.put<DocumentTypeDetail>(`${this.baseUrl}/${id}`, request);
  }

  saveSchema(id: string, request: SaveSchemaRequest) {
    return this.http.post<DocumentTypeDetail>(`${this.baseUrl}/${id}/schemas`, request);
  }

  delete(id: string) {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
