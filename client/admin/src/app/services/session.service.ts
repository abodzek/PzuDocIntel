import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CreateProjectRequest, ProjectDetail, ProjectListItem, Session } from '../models/project';

@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly http = inject(HttpClient);

  getSession() {
    return this.http.get<Session>('/api/session');
  }

  listProjects() {
    return this.http.get<ProjectListItem[]>('/api/projects');
  }

  createProject(request: CreateProjectRequest) {
    return this.http.post<ProjectDetail>('/api/projects', request);
  }
}
