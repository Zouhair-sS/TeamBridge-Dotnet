import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { EvenementDTO, TYPE_EVENEMENT_LABELS } from '../../../core/models/evenement.model';
import { AuthService } from '../../../core/services/auth.service';

import { HoverIntent } from '../../../shared/directives/hover-intent';
import { API_URL } from '../../../core/constants/api.constants';

@Component({
  selector: 'app-evenement-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, HoverIntent],
  templateUrl: './evenement-list.html',
  styleUrl: './evenement-list.scss'
})
export class EvenementList implements OnInit {
  private http        = inject(HttpClient);
  private authService = inject(AuthService);

  private readonly API = API_URL;

  evenements: EvenementDTO[]         = [];
  filteredEvenements: EvenementDTO[] = [];
  loading     = true;
  search      = '';
  filterType  = '';
  showPasses  = false;
  isAdmin     = this.authService.isAdmin();
  currentUser = this.authService.getCurrentUser();
  inscritIds  = new Set<number>();

  successMessage = '';
  errorMessage   = '';

  readonly TYPE_LABELS = TYPE_EVENEMENT_LABELS;

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.http.get<EvenementDTO[]>(`${this.API}/evenements`).subscribe({
      next: data => {
        this.evenements = Array.isArray(data) ? data : [];
        this.applyFilters();
        this.loading = false;
        if (this.currentUser?.id) {
          this.http.get<EvenementDTO[]>(`${this.API}/evenements/participant/${this.currentUser.id}`).subscribe({
            next: inscrits => inscrits.forEach(e => this.inscritIds.add(e.id)),
            error: () => {}
          });
        }
      },
      error: () => this.loading = false
    });
  }

  applyFilters(): void {
    this.filteredEvenements = this.evenements.filter(e => {
      const matchSearch = !this.search ||
        e.nom.toLowerCase().includes(this.search.toLowerCase()) ||
        (e.lieu || '').toLowerCase().includes(this.search.toLowerCase());
      const matchType  = !this.filterType || e.type === this.filterType;
      const matchPasse = this.showPasses || !e.estPasse;
      return matchSearch && matchType && matchPasse;
    });
  }

  isInscrit(id: number): boolean {
    return this.inscritIds.has(id);
  }

  toggleInscription(ev: EvenementDTO): void {
    if (!this.currentUser?.id) return;
    const userId      = this.currentUser.id;
    const evenementId = ev.id;

    if (this.isInscrit(evenementId)) {
      this.http.delete(`${this.API}/evenements/${evenementId}/desinscription/${userId}`).subscribe({
        next: () => {
          this.inscritIds.delete(evenementId);
          this.successMessage = 'Désinscription effectuée.';
          setTimeout(() => this.successMessage = '', 3000);
          this.load();
        },
        error: err => {
          this.errorMessage = err.error?.message || 'Erreur lors de la désinscription.';
          setTimeout(() => this.errorMessage = '', 4000);
        }
      });
    } else {
      this.http.post(`${this.API}/evenements/${evenementId}/inscription/${userId}`, {}).subscribe({
        next: () => {
          this.inscritIds.add(evenementId);
          this.successMessage = 'Inscription confirmée !';
          setTimeout(() => this.successMessage = '', 3000);
          this.load();
        },
        error: err => {
          this.errorMessage = err.error?.message || 'Erreur lors de l\'inscription.';
          setTimeout(() => this.errorMessage = '', 4000);
        }
      });
    }
  }

  getTypeBadgeClass(type: string): string {
    const map: Record<string, string> = {
      REUNION: 'badge-primary', FORMATION: 'badge-info',
      SORTIE: 'badge-success', MANIFESTATION: 'badge-warning', AUTRE: 'badge-info'
    };
    return 'badge ' + (map[type] || 'badge-info');
  }

  getTypeIcon(type: string): string {
    const icons: Record<string, string> = {
      REUNION: 'groups', FORMATION: 'school', SORTIE: 'explore', MANIFESTATION: 'campaign', AUTRE: 'event'
    };
    return icons[type] || 'event';
  }

  hoveredId: number | null = null;
  onHoverClose(id: number): void {
    if (this.hoveredId === id) this.hoveredId = null;
  }

  getCountdown(ev: EvenementDTO): { label: string; state: 'futur' | 'live' | 'past' } {
    const now = Date.now();
    const debut = new Date(ev.dateDebut).getTime();
    const fin = new Date(ev.dateFin || ev.dateDebut).getTime();
    if (now >= debut && now <= fin) return { label: 'En cours maintenant', state: 'live' };
    const diff = Math.abs((now < debut ? debut : fin) - now);
    const jours = Math.floor(diff / 86_400_000);
    const heures = Math.floor((diff % 86_400_000) / 3_600_000);
    const minutes = Math.floor((diff % 3_600_000) / 60_000);
    const duree = jours > 0 ? `${jours} j ${heures} h` : heures > 0 ? `${heures} h ${minutes} min` : `${minutes} min`;
    return now < debut
      ? { label: `Commence dans ${duree}`, state: 'futur' }
      : { label: `Terminé il y a ${duree}`, state: 'past' };
  }

  getDuree(ev: EvenementDTO): string {
    if (!ev.dateFin) return '—';
    const min = Math.round((new Date(ev.dateFin).getTime() - new Date(ev.dateDebut).getTime()) / 60_000);
    if (min <= 0) return '—';
    if (min >= 1440) return `${Math.round(min / 1440)} jour(s)`;
    const h = Math.floor(min / 60), m = min % 60;
    return h ? `${h} h${m ? ' ' + String(m).padStart(2, '0') : ''}` : `${m} min`;
  }

  getRemplissage(ev: EvenementDTO): number | null {
    if (!ev.capaciteMax) return null;
    return Math.min(100, Math.round(((ev.nbParticipants ?? 0) / ev.capaciteMax) * 100));
  }

  get upcomingCount(): number { return this.evenements.filter(e => !e.estPasse).length; }
}
