import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { TacheDTO, STATUT_TACHE_LABELS, PRIORITE_LABELS } from '../../../core/models/tache.model';

import { HoverIntent } from '../../../shared/directives/hover-intent';
import { TacheDetailsPop } from '../../../shared/components/ui/tache-details-pop/tache-details-pop';
import { API_URL } from '../../../core/constants/api.constants';
@Component({
  selector: 'app-tache-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, HoverIntent, TacheDetailsPop],
  templateUrl: './tache-list.html',
  styleUrl: './tache-list.scss'
})
export class TacheList implements OnInit {
  hoveredId: number | null = null;
  onHoverClose(id: number): void {
    if (this.hoveredId === id) this.hoveredId = null;
  }
  private http  = inject(HttpClient);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  taches:  TacheDTO[] = [];
  loading  = true;
  search   = '';
  filterStatut = '';

  retardOnly = false;

  readonly STATUT_LABELS   = STATUT_TACHE_LABELS;
  readonly PRIORITE_LABELS = PRIORITE_LABELS;

  ngOnInit(): void {
    this.retardOnly = this.route.snapshot.queryParamMap.get('retard') === 'true';

    this.http.get<TacheDTO[]>(`${API_URL}/taches`).subscribe({
      next: d => { this.taches = d; this.loading = false; },
      error: () => this.loading = false
    });
  }

  get pageTitle(): string {
    return this.retardOnly ? 'Tâches en retard' : 'Toutes les tâches';
  }

  get filtered(): TacheDTO[] {
    return this.taches.filter(t => {
      const matchSearch  = !this.search || t.titre.toLowerCase().includes(this.search.toLowerCase());
      const matchStatut  = !this.filterStatut || t.statut === this.filterStatut;
      const matchRetard  = !this.retardOnly || this.isRetard(t);
      return matchSearch && matchStatut && matchRetard;
    });
  }

  isRetard(t: TacheDTO): boolean {
    if (!t.dateEcheance || t.statut === 'TERMINEE') return false;
    return new Date(t.dateEcheance) < new Date();
  }

  getPrioriteClass(p: string): string {
    return ({ HAUTE: 'badge-danger', MOYENNE: 'badge-warning', BASSE: 'badge-info' } as any)[p] || '';
  }

  getStatutIcon(statut: string): string {
    return ({
      A_FAIRE: '/icons/clock.png',
      EN_COURS: '/icons/status-pending.png',
      A_VALIDER: '/icons/status-idea.png',
      TERMINEE: '/icons/status-finished.png'
    } as Record<string, string>)[statut] || '/icons/status-pending.png';
  }

  clearRetard(): void {
    this.retardOnly = false;
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: {},
      queryParamsHandling: ''
    });
  }
}
