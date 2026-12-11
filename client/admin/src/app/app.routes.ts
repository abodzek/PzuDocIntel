import { Routes } from '@angular/router';
import { DocumentTypeListComponent } from './pages/document-type-list/document-type-list.component';
import { DocumentTypeFormComponent } from './pages/document-type-form/document-type-form.component';
import { DocumentTypeImportComponent } from './pages/document-type-import/document-type-import.component';
import { ReviewQueueComponent } from './pages/review-queue/review-queue.component';
import { ProjectAdminComponent } from './pages/project-admin/project-admin.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'document-types' },
  { path: 'document-types', component: DocumentTypeListComponent },
  { path: 'document-types/new', component: DocumentTypeFormComponent },
  { path: 'document-types/import', component: DocumentTypeImportComponent },
  { path: 'document-types/:id', component: DocumentTypeFormComponent },
  { path: 'review', component: ReviewQueueComponent },
  { path: 'projects', component: ProjectAdminComponent },
  { path: '**', redirectTo: 'document-types' },
];
