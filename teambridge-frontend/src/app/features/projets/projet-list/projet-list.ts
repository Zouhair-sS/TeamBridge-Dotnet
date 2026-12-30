import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';
import { HoverIntent } from '../../../shared/directives/hover-intent';
import { API_URL } from '../../../core/constants/api.constants';

interface ProjetDTO {
  id: number; nom: string; description?: string; statut: string;
  responsableNom?: string; responsablePrenom?: string; equipeNom?: string;
  dateDebut?: string; dateFinPrevue?: string;
  nbTaches?: number; nbTachesTerminees?: number; nbParticipants?: number;
  estEnRetard?: boolean; budgetPrevu?: number;
  budgetConsomme?: number; pourcentageBudget?: number;
}

const STATUT_LABELS: Record<string, string> = {
  IDEE: 'Idée', EN_COURS: 'En cours',
  TERMINE: 'Terminé', SUSPENDU: 'Suspendu'
};

@Component({
  selector: 'app-projet-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, HoverIntent],
  templateUrl: './projet-list.html',
  styleUrl: './projet-list.scss'
})
export class ProjetList implements OnInit {
  private http  = inject(HttpClient);
  private auth  = inject(AuthService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  projets: ProjetDTO[] = [];
  loading = true;
  search  = '';
  filterStatut = '';

  statutFilter: string | null = null;

  deleteConfirmId: number | null = null;
  deleteConfirmNom = '';
  deleteLoading    = false;
  errorMessage     = '';
  successMessage   = '';

  isResponsable = this.auth.isResponsable();
  readonly STATUT_LABELS = STATUT_LABELS;

  ngOnInit(): void {
    this.statutFilter = this.route.snapshot.queryParamMap.get('statut');
    if (this.statutFilter) {
      this.filterStatut = this.statutFilter;
    }
    this.load();
  }

  load(): void {
    this.loading = true;
    this.http.get<ProjetDTO[]>(`${API_URL}/projets`).subscribe({
      next: data => { this.projets = Array.isArray(data) ? data : []; this.loading = false; },
      error: () => this.loading = false
    });
  }

  get filtered(): ProjetDTO[] {
    return this.projets.filter(p => {
      const matchSearch = !this.search || p.nom.toLowerCase().includes(this.search.toLowerCase());
      const matchStatut = !this.filterStatut || p.statut === this.filterStatut;
      return matchSearch && matchStatut;
    });
  }

  get pageTitle(): string {
    if (this.statutFilter === 'EN_COURS') return 'Projets en cours';
    if (this.statutFilter === 'TERMINE')  return 'Projets terminés';
    if (this.statutFilter === 'SUSPENDU') return 'Projets suspendus';
    if (this.statutFilter === 'IDEE')     return 'Projets en idée';
    return 'Projets';
  }

  clearFilter(): void {
    this.statutFilter = null;
    this.filterStatut = '';
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: {},
      queryParamsHandling: ''
    });
  }

  getStatutClass(statut: string): string {
    return ({ EN_COURS: 'badge-info', TERMINE: 'badge-success',
              IDEE: 'badge-warning', SUSPENDU: 'badge-danger' }[statut]) || 'badge-info';
  }

  getStatutIcon(statut: string): string {
    return ({
      IDEE: '/icons/status-idea.png',
      EN_COURS: '/icons/status-pending.png',
      TERMINE: '/icons/status-finished.png',
      SUSPENDU: '/icons/status-suspended.png'
    }[statut]) || '/icons/status-pending.png';
  }

  hoveredId: number | null = null;

  onHoverClose(p: ProjetDTO): void {
    if (this.hoveredId === p.id) this.hoveredId = null;
  }

  getTimeProgress(p: ProjetDTO): number | null {
    if (!p.dateDebut || !p.dateFinPrevue) return null;
    const start = new Date(p.dateDebut).getTime();
    const end = new Date(p.dateFinPrevue).getTime();
    if (end <= start) return null;
    const pct = ((Date.now() - start) / (end - start)) * 100;
    return Math.max(0, Math.min(100, Math.round(pct)));
  }

  formatMad(value: number): string {
    return Math.round(value).toLocaleString('fr-FR');
  }

  getDaysLeft(p: ProjetDTO): number | null {
    if (!p.dateFinPrevue) return null;
    return Math.ceil((new Date(p.dateFinPrevue).getTime() - Date.now()) / 86_400_000);
  }

  getProgress(p: ProjetDTO): number {
    if (!p.nbTaches || p.nbTaches === 0) return 0;
    return Math.round(((p.nbTachesTerminees ?? 0) / p.nbTaches) * 100);
  }

  confirmDelete(p: ProjetDTO): void { this.deleteConfirmId = p.id; this.deleteConfirmNom = p.nom; }
  cancelDelete():  void { this.deleteConfirmId = null; }

  doDelete(): void {
    if (!this.deleteConfirmId) return;
    this.deleteLoading = true;
    this.http.delete(`${API_URL}/projets/${this.deleteConfirmId}`).subscribe({
      next: () => {
        this.projets = this.projets.filter(p => p.id !== this.deleteConfirmId);
        this.deleteConfirmId = null; this.deleteLoading = false;
        this.successMessage = `Projet "${this.deleteConfirmNom}" supprimé.`;
        setTimeout(() => this.successMessage = '', 4000);
      },
      error: err => {
        this.deleteLoading = false; this.deleteConfirmId = null;
        this.errorMessage = err.error?.message || 'Erreur lors de la suppression.';
        setTimeout(() => this.errorMessage = '', 5000);
      }
    });
  }

  get enCoursCount(): number { return this.projets.filter(p => p.statut === 'EN_COURS').length; }
  get enRetardCount(): number {
    return this.projets.filter(p => {
      if (!p.dateFinPrevue || p.statut === 'TERMINE') return false;
      return new Date(p.dateFinPrevue) < new Date();
    }).length;
  }
}
