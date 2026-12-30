import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { TacheDTO, StatutTache, STATUT_TACHE_LABELS, PRIORITE_LABELS } from '../../../core/models/tache.model';
import { AuthService } from '../../../core/services/auth.service';

type KanbanColumn = { key: StatutTache; label: string; color: string; tasks: TacheDTO[] };

import { HoverIntent } from '../../../shared/directives/hover-intent';
import { TacheDetailsPop } from '../../../shared/components/ui/tache-details-pop/tache-details-pop';
import { API_URL } from '../../../core/constants/api.constants';
@Component({
  selector: 'app-tache-kanban',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, HoverIntent, TacheDetailsPop],
  templateUrl: './tache-kanban.html',
  styleUrl: './tache-kanban.scss'
})
export class TacheKanban implements OnInit {
  hoveredId: number | null = null;
  onHoverClose(id: number): void {
    if (this.hoveredId === id) this.hoveredId = null;
  }
  private http = inject(HttpClient);
  private authService = inject(AuthService);

  isResponsable = this.authService.isResponsable();

  private readonly API = API_URL;
  loading = true;
  viewMode: 'kanban' | 'list' = 'kanban';
  allTaches: TacheDTO[] = [];

  columns: KanbanColumn[] = [
    { key: 'A_FAIRE',   label: 'À faire',    color: '#8A92A6', tasks: [] },
    { key: 'EN_COURS',  label: 'En cours',   color: '#4A5F8F', tasks: [] },
    { key: 'A_VALIDER', label: 'À valider',  color: '#C98B2B', tasks: [] },
    { key: 'TERMINEE',  label: 'Terminée',   color: '#0D1C42', tasks: [] }
  ];

  readonly PRIORITE_LABELS = PRIORITE_LABELS;
  readonly STATUT_LABELS   = STATUT_TACHE_LABELS;

  ngOnInit(): void { this.loadTaches(); }

  loadTaches(): void {
    const user = this.authService.getCurrentUser();
    const url = user?.role === 'ADMIN' || user?.role === 'RESPONSABLE'
      ? `${this.API}/taches`
      : `${this.API}/taches/assigne/${user?.id}`;

    this.http.get<TacheDTO[]>(url).subscribe({
      next: data => {
        this.allTaches = Array.isArray(data) ? data : [];
        this.distributeToColumns();
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  distributeToColumns(): void {
    this.columns.forEach(col => {
      col.tasks = this.allTaches.filter(t => t.statut === col.key);
    });
  }

  onStatutChange(tache: TacheDTO, newStatut: StatutTache): void {
    const payload = { statut: newStatut };
    this.http.put<TacheDTO>(`${this.API}/taches/${tache.id}`, payload).subscribe({
      next: () => {
        const index = this.allTaches.findIndex(t => t.id === tache.id);
        if (index !== -1) {
          this.allTaches[index] = { ...this.allTaches[index], statut: newStatut };
        }
        this.distributeToColumns();
      },
      error: () => this.loadTaches()
    });
  }

  getPrioriteClass(priorite: string): string {
    return { HAUTE: 'badge-danger', MOYENNE: 'badge-warning', BASSE: 'badge-info' }[priorite] ?? 'badge-info';
  }

  getStatutIcon(statut: string): string {
    return {
      A_FAIRE: '/icons/clock.png',
      EN_COURS: '/icons/status-pending.png',
      A_VALIDER: '/icons/status-idea.png',
      TERMINEE: '/icons/status-finished.png'
    }[statut] ?? '/icons/status-pending.png';
  }

  get totalCount(): number { return this.allTaches.length; }
  get doneCount(): number  { return this.allTaches.filter(t => t.statut === 'TERMINEE').length; }
  get lateCount(): number  { return this.allTaches.filter(t => t.estEnRetard).length; }
}
