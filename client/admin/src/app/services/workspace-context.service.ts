import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import {
  ProjectListItem,
  ProjectRole,
  Session,
  WorkMode,
  availableWorkModes,
  hasRole,
} from '../models/project';
import { SessionService } from './session.service';

const PROJECT_KEY = 'docintel.projectId';
const MODE_KEY = 'docintel.workMode';

@Injectable({ providedIn: 'root' })
export class WorkspaceContextService {
  private readonly sessionApi = inject(SessionService);

  private readonly sessionSignal = signal<Session | null>(null);
  private readonly projectIdSignal = signal<string | null>(localStorage.getItem(PROJECT_KEY));
  private readonly workModeSignal = signal<WorkMode | null>(readStoredMode());

  readonly session = this.sessionSignal.asReadonly();
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly projects = computed(() => this.sessionSignal()?.projects ?? []);
  readonly user = computed(() => this.sessionSignal()?.user ?? null);

  readonly currentProject = computed<ProjectListItem | null>(() => {
    const id = this.projectIdSignal();
    const projects = this.projects();
    if (!id) {
      return projects[0] ?? null;
    }
    return projects.find((p) => p.id === id) ?? projects[0] ?? null;
  });

  readonly projectId = computed(() => this.currentProject()?.id ?? null);
  readonly roles = computed(() => this.currentProject()?.roles ?? ProjectRole.None);

  readonly availableModes = computed(() => availableWorkModes(this.roles()));

  readonly workMode = computed(() => {
    const available = this.availableModes();
    const selected = this.workModeSignal();
    if (selected && available.includes(selected)) {
      return selected;
    }
    return available[0] ?? null;
  });

  readonly canDesign = computed(() =>
    hasRole(this.roles(), ProjectRole.Designer) || hasRole(this.roles(), ProjectRole.Administrator));

  async init(): Promise<void> {
    this.loading.set(true);
    this.error.set(null);
    try {
      const session = await firstValueFrom(this.sessionApi.getSession());
      this.sessionSignal.set(session);
      this.ensureProjectSelection(session.projects);
      this.ensureWorkMode();
    } catch {
      this.error.set('Nie udało się wczytać sesji. Sprawdź, czy API działa.');
    } finally {
      this.loading.set(false);
    }
  }

  selectProject(projectId: string): void {
    this.projectIdSignal.set(projectId);
    localStorage.setItem(PROJECT_KEY, projectId);
    this.ensureWorkMode();
  }

  setWorkMode(mode: WorkMode): void {
    if (!this.availableModes().includes(mode)) {
      return;
    }
    this.workModeSignal.set(mode);
    localStorage.setItem(MODE_KEY, mode);
  }

  async refreshProjects(): Promise<void> {
    const session = await firstValueFrom(this.sessionApi.getSession());
    this.sessionSignal.set(session);
    this.ensureProjectSelection(session.projects);
    this.ensureWorkMode();
  }

  private ensureProjectSelection(projects: ProjectListItem[]): void {
    if (projects.length === 0) {
      this.projectIdSignal.set(null);
      localStorage.removeItem(PROJECT_KEY);
      return;
    }

    const current = this.projectIdSignal();
    if (!current || !projects.some((p) => p.id === current)) {
      this.selectProject(projects[0].id);
    }
  }

  private ensureWorkMode(): void {
    const available = this.availableModes();
    const selected = this.workModeSignal();
    if (!selected || !available.includes(selected)) {
      const fallback = available[0] ?? null;
      this.workModeSignal.set(fallback);
      if (fallback) {
        localStorage.setItem(MODE_KEY, fallback);
      } else {
        localStorage.removeItem(MODE_KEY);
      }
    }
  }
}

function readStoredMode(): WorkMode | null {
  const raw = localStorage.getItem(MODE_KEY);
  if (raw === WorkMode.Administrator || raw === WorkMode.Designer || raw === WorkMode.Verifier) {
    return raw;
  }
  return null;
}
