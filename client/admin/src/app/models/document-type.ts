export interface DocumentTypeListItem {
  id: string;
  code: string;
  name: string;
  isActive: boolean;
  currentSchemaVersion: number | null;
  updatedAtUtc: string;
}

export interface DocumentSchema {
  id: string;
  version: number;
  schemaJson: string;
  notes: string | null;
  isCurrent: boolean;
  createdAtUtc: string;
}

export interface DocumentTypeDetail {
  id: string;
  code: string;
  name: string;
  description: string | null;
  classificationHints: string | null;
  isActive: boolean;
  createdAtUtc: string;
  updatedAtUtc: string;
  schemas: DocumentSchema[];
}

export interface CreateDocumentTypeRequest {
  code: string;
  name: string;
  description?: string | null;
  classificationHints?: string | null;
  schemaJson?: string | null;
}

export interface UpdateDocumentTypeRequest {
  name: string;
  description?: string | null;
  classificationHints?: string | null;
  isActive: boolean;
}

export interface SaveSchemaRequest {
  schemaJson: string;
  notes?: string | null;
  createNewVersion: boolean;
}

export interface SchemaImportPreviewRequest {
  schemaJson: string;
}

export interface SchemaImportPreview {
  schemaJson: string;
  suggestedCode: string;
  suggestedName: string;
  suggestedDescription: string | null;
}

export interface ImportDocumentTypeRequest {
  schemaJson: string;
  code: string;
  name: string;
  description?: string | null;
  classificationHints?: string | null;
}
