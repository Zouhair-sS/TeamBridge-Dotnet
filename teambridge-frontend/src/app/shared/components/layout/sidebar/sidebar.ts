import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';

interface NavItem {
  label: string;
  icon: string;
  route: string;
  roles?: string[];
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss'
})
export class Sidebar {
  private authService = inject(AuthService);
  private router = inject(Router);

  currentUser$ = this.authService.currentUser$;
  isCollapsed = false;

  navItems: NavItem[] = [
    { label: 'Tableau de bord', icon: 'dashboard', route: '/dashboard' },
    { label: 'Projets', icon: 'folder', route: '/projets' },
    { label: 'Tâches', icon: 'task_alt', route: '/taches' },
    { label: 'Équipes', icon: 'group', route: '/equipes' },
    { label: 'Événements', icon: 'event', route: '/evenements' },
    { label: 'Compétences', icon: 'psychology', route: '/competences', roles: ['ADMIN'] },
    { label: 'Notifications', icon: 'notifications', route: '/notifications' },
    { label: 'Utilisateurs', icon: 'manage_accounts', route: '/users', roles: ['ADMIN'] },
  ];

  get visibleNavItems(): NavItem[] {
    const user = this.authService.getCurrentUser();
    return this.navItems.filter(item =>
      !item.roles || (user && item.roles.includes(user.role))
    );
  }

  toggleSidebar(): void { this.isCollapsed = !this.isCollapsed; }
  logout(): void { this.authService.logout(); }

  get userInitials(): string {
    const user = this.authService.getCurrentUser();
    if (!user) return 'TB';
    return `${user.prenom[0]}${user.nom[0]}`.toUpperCase();
  }
}
