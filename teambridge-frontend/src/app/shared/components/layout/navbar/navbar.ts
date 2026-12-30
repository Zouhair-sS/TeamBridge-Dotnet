import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';
import { ClickOutsideDirective } from '../../../directives/click-outside';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule, ClickOutsideDirective],
  templateUrl: './navbar.html',
  styleUrl: './navbar.scss'
})
export class Navbar {
  private authService = inject(AuthService);
  currentUser$ = this.authService.currentUser$;
  dropdownOpen = false;

  toggleDropdown(): void { this.dropdownOpen = !this.dropdownOpen; }
  closeDropdown(): void { this.dropdownOpen = false; }
  logout(): void { this.authService.logout(); }

  get userInitials(): string {
    const user = this.authService.getCurrentUser();
    if (!user) return 'TB';
    return `${user.prenom[0]}${user.nom[0]}`.toUpperCase();
  }
}
