import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { API_URL } from '../../../core/constants/api.constants';

interface UserDTO {
  id: number;
  nom: string;
  prenom: string;
  email: string;
  role: string;
  poste?: string;
  telephone?: string;
  dateInscription?: string;
  derniereConnexion?: string;
}

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './user-list.html',
  styleUrl: './user-list.scss'
})
export class UserList implements OnInit {
  private http = inject(HttpClient);

  users: UserDTO[] = [];
  filteredUsers: UserDTO[] = [];
  loading = true;
  errorMessage = '';
  searchTerm = '';
  selectedRole = '';
  showDeleteConfirm: number | null = null;

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading = true;
    this.errorMessage = '';

    this.http.get<any>(`${API_URL}/users`).subscribe({
      next: (data) => {
        let list: UserDTO[] = [];
        if (Array.isArray(data)) {
          list = data;
        } else if (data && Array.isArray(data.content)) {
          list = data.content;
        } else if (data && typeof data === 'object') {
          list = [data];
        }

        this.users = list;
        this.filteredUsers = list;
        this.loading = false;
      },
      error: (err) => {
        this.loading = false;
        const msg = err.error?.message || err.message || `Status ${err.status}`;
        this.errorMessage = `Erreur: ${msg}`;
        console.error('UserList error:', err);
      }
    });
  }

  filterUsers(): void {
    const term = this.searchTerm.toLowerCase();
    const role = this.selectedRole;

    this.filteredUsers = this.users.filter(u => {
      const matchSearch = !term ||
        (u.prenom + ' ' + u.nom).toLowerCase().includes(term) ||
        u.email.toLowerCase().includes(term);
      const matchRole = !role || u.role === role;
      return matchSearch && matchRole;
    });
  }

  getRoleBadgeClass(role: string): string {
    const map: Record<string, string> = {
      ADMIN: 'badge-danger',
      RESPONSABLE: 'badge-warning',
      MEMBRE: 'badge-success'
    };
    return 'badge ' + (map[role] || 'badge-info');
  }

  confirmDelete(id: number): void { this.showDeleteConfirm = id; }
  cancelDelete(): void { this.showDeleteConfirm = null; }

  deleteUser(id: number): void {
    this.http.delete(`${API_URL}/users/${id}`).subscribe({
      next: () => {
        this.users = this.users.filter(u => u.id !== id);
        this.filteredUsers = this.filteredUsers.filter(u => u.id !== id);
        this.showDeleteConfirm = null;
      },
      error: (err) => {
        this.errorMessage = err.error?.message || 'Erreur lors de la suppression.';
        this.showDeleteConfirm = null;
      }
    });
  }
}
