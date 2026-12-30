import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';
import { roleGuard } from './core/guards/role-guard';

export const routes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },

  { path: 'auth/login',
    loadComponent: () => import('./features/auth/login/login').then(m => m.Login) },
  { path: 'auth/register',
    loadComponent: () => import('./features/auth/register/register').then(m => m.Register) },
  { path: 'auth', redirectTo: 'auth/login', pathMatch: 'full' },

  { path: 'dashboard', canActivate: [authGuard],
    loadComponent: () => import('./features/dashboard/dashboard/dashboard').then(m => m.Dashboard) },

  { path: 'projets', canActivate: [authGuard],
    loadComponent: () => import('./features/projets/projet-list/projet-list').then(m => m.ProjetList) },
  { path: 'projets/new', canActivate: [authGuard, roleGuard], data: { roles: ['ADMIN', 'RESPONSABLE'] },
    loadComponent: () => import('./features/projets/projet-form/projet-form').then(m => m.ProjetForm) },
  { path: 'projets/:id/edit', canActivate: [authGuard, roleGuard], data: { roles: ['ADMIN', 'RESPONSABLE'] },
    loadComponent: () => import('./features/projets/projet-form/projet-form').then(m => m.ProjetForm) },

  { path: 'taches', canActivate: [authGuard],
    loadComponent: () => import('./features/taches/tache-kanban/tache-kanban').then(m => m.TacheKanban) },
  { path: 'taches/list', canActivate: [authGuard],
    loadComponent: () => import('./features/taches/tache-list/tache-list').then(m => m.TacheList) },
  { path: 'taches/new', canActivate: [authGuard],
    loadComponent: () => import('./features/taches/tache-form/tache-form').then(m => m.TacheForm) },
  { path: 'taches/:id/edit', canActivate: [authGuard],
    loadComponent: () => import('./features/taches/tache-form/tache-form').then(m => m.TacheForm) },
  { path: 'taches/:id', canActivate: [authGuard],
    loadComponent: () => import('./features/taches/tache-detail/tache-detail').then(m => m.TacheDetail) },

  { path: 'equipes', canActivate: [authGuard],
    loadComponent: () => import('./features/equipes/equipe-list/equipe-list').then(m => m.EquipeList) },
  { path: 'equipes/new', canActivate: [authGuard, roleGuard], data: { roles: ['ADMIN', 'RESPONSABLE'] },
    loadComponent: () => import('./features/equipes/equipe-form/equipe-form').then(m => m.EquipeForm) },
  { path: 'equipes/:id/edit', canActivate: [authGuard, roleGuard], data: { roles: ['ADMIN', 'RESPONSABLE'] },
    loadComponent: () => import('./features/equipes/equipe-form/equipe-form').then(m => m.EquipeForm) },

  { path: 'evenements', canActivate: [authGuard],
    loadComponent: () => import('./features/evenements/evenement-list/evenement-list').then(m => m.EvenementList) },
  { path: 'evenements/new', canActivate: [authGuard, roleGuard], data: { roles: ['ADMIN', 'RESPONSABLE'] },
    loadComponent: () => import('./features/evenements/evenement-form/evenement-form').then(m => m.EvenementForm) },
  { path: 'evenements/:id/edit', canActivate: [authGuard, roleGuard], data: { roles: ['ADMIN', 'RESPONSABLE'] },
    loadComponent: () => import('./features/evenements/evenement-form/evenement-form').then(m => m.EvenementForm) },

  { path: 'competences', canActivate: [authGuard, roleGuard], data: { roles: ['ADMIN'] },
    loadComponent: () => import('./features/competences/competence-list/competence-list').then(m => m.CompetenceList) },

  { path: 'notifications', canActivate: [authGuard],
    loadComponent: () => import('./features/notifications/notifications').then(m => m.Notifications) },

  { path: 'users', canActivate: [authGuard, roleGuard], data: { roles: ['ADMIN'] },
    loadComponent: () => import('./features/users/user-list/user-list').then(m => m.UserList) },
  { path: 'users/new', canActivate: [authGuard, roleGuard], data: { roles: ['ADMIN'] },
    loadComponent: () => import('./features/users/user-form/user-form').then(m => m.UserForm) },
  { path: 'users/:id', canActivate: [authGuard, roleGuard], data: { roles: ['ADMIN'] },
    loadComponent: () => import('./features/users/user-detail/user-detail').then(m => m.UserDetail) },
  { path: 'users/:id/edit', canActivate: [authGuard, roleGuard], data: { roles: ['ADMIN'] },
    loadComponent: () => import('./features/users/user-form/user-form').then(m => m.UserForm) },

  { path: 'profile', canActivate: [authGuard],
    loadComponent: () => import('./features/profile/profile/profile').then(m => m.Profile) },

  { path: '**', redirectTo: '/dashboard' }
];
