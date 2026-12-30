import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { forkJoin } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { HoverIntent } from '../../../shared/directives/hover-intent';
import { API_URL } from '../../../core/constants/api.constants';

interface MembreEquipe { id: number; nom: string; prenom: string; email: string; role: string; poste?: string; }
interface EquipeStats {
  nbMembres?: number; nbProjets?: number; nbProjetsActifs?: number; nbTachesTerminees?: number;
  competences?: string[]; repartitionRoles?: Record<string, number>;
}
interface EquipeDetails {
  membres: MembreEquipe[];
  stats: EquipeStats;
  roles: { label: string; count: number; percent: number }[];
}
const ROLE_LABELS: Record<string, string> = { ADMIN: 'Admin', RESPONSABLE: 'Responsable', MEMBRE: 'Membre' };

export interface EquipeDTO {
  id: number;
  nom: string;
  description?: string;
  departement?: string;
  nbMembres?: number;
  nbProjets?: number;
  chefId?: number;
  chefNom?: string;
  chefPrenom?: string;
  dateCreation?: string;
}

@Component({
  selector: 'app-equipe-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, HoverIntent],
  templateUrl: './equipe-list.html',
  styleUrl: './equipe-list.scss'
})
export class EquipeList implements OnInit {
  private http = inject(HttpClient);
  private authService = inject(AuthService);

  equipes: EquipeDTO[] = [];
  filteredEquipes: EquipeDTO[] = [];
  loading = true;
  search = '';
  showDeleteConfirm: number | null = null;
  deleteConfirmNom = '';
  deleteLoading = false;
  successMessage = '';
  errorMessage = '';
  isAdmin = this.authService.isAdmin();

  hoveredId: number | null = null;
  details = new Map<number, EquipeDetails | 'loading' | 'error'>();

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.details.clear();
    this.http.get<EquipeDTO[]>(`${API_URL}/equipes`).subscribe({
      next: data => {
        this.equipes = Array.isArray(data) ? data : [];
        this.filteredEquipes = this.equipes;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  onHoverOpen(e: EquipeDTO): void {
    this.hoveredId = e.id;
    if (this.details.has(e.id) && this.details.get(e.id) !== 'error') return;
    this.details.set(e.id, 'loading');

    const API = `${API_URL}/equipes`;
    forkJoin({
      membres: this.http.get<MembreEquipe[]>(`${API}/${e.id}/membres`),
      stats: this.http.get<EquipeStats>(`${API}/${e.id}/stats`),
    }).subscribe({
      next: ({ membres, stats }) => {
        const repartition = stats.repartitionRoles ?? {};
        const total = Object.values(repartition).reduce((a, b) => a + b, 0) || 1;
        this.details.set(e.id, {
          membres,
          stats,
          roles: Object.entries(repartition).map(([role, count]) => ({
            label: ROLE_LABELS[role] ?? role,
            count,
            percent: Math.round((count / total) * 100),
          })),
        });
      },
      error: () => this.details.set(e.id, 'error'),
    });
  }

  onHoverClose(e: EquipeDTO): void {
    if (this.hoveredId === e.id) this.hoveredId = null;
  }

  loaded(id: number): EquipeDetails | null {
    const d = this.details.get(id);
    return d && typeof d === 'object' ? d : null;
  }

  filter(): void {
    this.filteredEquipes = this.equipes.filter(e =>
      !this.search ||
      e.nom.toLowerCase().includes(this.search.toLowerCase()) ||
      (e.departement || '').toLowerCase().includes(this.search.toLowerCase())
    );
  }

  confirmDelete(e: EquipeDTO): void {
    this.showDeleteConfirm = e.id;
    this.deleteConfirmNom = e.nom;
  }

  cancelDelete(): void {
    this.showDeleteConfirm = null;
    this.deleteConfirmNom = '';
  }

  deleteEquipe(id: number): void {
    this.deleteLoading = true;
    const nom = this.deleteConfirmNom;
    this.http.delete(`${API_URL}/equipes/` + id).subscribe({
      next: () => {
        this.equipes = this.equipes.filter(e => e.id !== id);
        this.filter();
        this.showDeleteConfirm = null;
        this.deleteLoading = false;
        this.successMessage = 'Equipe "' + nom + '" supprimee avec succes.';
        setTimeout(() => this.successMessage = '', 4000);
      },
      error: err => {
        this.deleteLoading = false;
        this.showDeleteConfirm = null;
        this.errorMessage = err.error?.message || 'Erreur lors de la suppression.';
        setTimeout(() => this.errorMessage = '', 5000);
      }
    });
  }
}
