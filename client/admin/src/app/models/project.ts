export enum ProjectRole {
  None = 0,
  Administrator = 1,
  Designer = 2,
  Verifier = 4,
}

export enum WorkMode {
  Administrator = 'administrator',
  Designer = 'designer',
  Verifier = 'verifier',
}

export interface ProjectListItem {
  id: string;
  code: string;
  name: string;
  isActive: boolean;
  roles: ProjectRole;
  updatedAtUtc: string;
}

export interface ProjectDetail {
  id: string;
  code: string;
  name: string;
  description: string | null;
  isActive: boolean;
  roles: ProjectRole;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface CurrentUser {
  id: string;
  email: string;
  displayName: string;
}

export interface Session {
  user: CurrentUser;
  projects: ProjectListItem[];
}

export interface CreateProjectRequest {
  code: string;
  name: string;
  description?: string | null;
}

export function hasRole(roles: ProjectRole, role: ProjectRole): boolean {
  return (roles & role) === role;
}

export function hasAnyRole(roles: ProjectRole, mask: ProjectRole): boolean {
  return (roles & mask) !== 0;
}

export function availableWorkModes(roles: ProjectRole): WorkMode[] {
  const modes: WorkMode[] = [];
  if (hasRole(roles, ProjectRole.Administrator)) {
    modes.push(WorkMode.Administrator);
  }
  if (hasRole(roles, ProjectRole.Designer)) {
    modes.push(WorkMode.Designer);
  }
  if (hasRole(roles, ProjectRole.Verifier)) {
    modes.push(WorkMode.Verifier);
  }
  return modes;
}
