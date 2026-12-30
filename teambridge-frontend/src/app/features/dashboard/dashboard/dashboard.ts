import { CountUp } from '../../../shared/directives/count-up';
import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { catchError, forkJoin, of } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { API_URL } from '../../../core/constants/api.constants';

interface DashboardStats {
  nbProjets?: number;
  nbProjetsEnCours?: number;
  nbProjetsTermines?: number;
  nbProjetsEnRetard?: number;
  nbTaches?: number;
  nbTachesTerminees?: number;
  nbTachesEnRetard?: number;
  nbUtilisateurs?: number;
  nbAdmins?: number;
  nbResponsables?: number;
  nbMembres?: number;
  nbEvenementsAVenir?: number;
  budgetTotalPrevu?: number;
  budgetTotalConsomme?: number;
  pourcentageBudgetGlobal?: number;
  projetsParStatut?: Record<string, number>;
  tachesParPriorite?: Record<string, number>;
}

interface ProjetSummary {
  id: number;
  nom: string;
  statut: string;
  nbTaches?: number;
  nbTachesTerminees?: number;
  nbParticipants?: number;
  dateFinPrevue?: string;
}

interface TacheSummary {
  id: number;
  titre: string;
  statut: string;
  priorite: string;
  projetNom?: string;
  assignePrenom?: string;
  assigneNom?: string;
  dateEcheance?: string;
  estEnRetard?: boolean;
}

interface EvenementSummary {
  id: number;
  nom: string;
  type: string;
  dateDebut: string;
  lieu?: string;
  nbParticipants?: number;
  capaciteMax?: number;
  estPasse?: boolean;
}

export interface TaskStageBlock {
  key: string;
  label: string;
  count: number;
  percentage: number;
  flexGrow: number;
  variant: 'sage' | 'olive' | 'lime' | 'forest';
}

export interface ProjectPillar {
  id: number;
  nom: string;
  percentage: number;
  detail: string;
  variant: 'sage' | 'lime' | 'mist';
}

export interface EventCardItem {
  id: number;
  nom: string;
  dateLabel: string;
  meta: string;
  shade: 'lime' | 'forest' | 'sage' | 'mist';
}

export interface PriorityTaskItem {
  id: number;
  titre: string;
  projetNom: string;
  assignee: string;
  statusLabel: string;
  dueLabel: string;
  isLate: boolean;
  isHigh: boolean;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule, CountUp],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard implements OnInit {
  private authService = inject(AuthService);
  private http = inject(HttpClient);
  private router = inject(Router);

  currentUser = this.authService.getCurrentUser();
  stats: DashboardStats = {};
  loading = true;

  isAdmin = this.authService.isAdmin();
  isResponsable = this.authService.isResponsable();
  isMembre = !this.authService.isResponsable();

  taskStageBlocks: TaskStageBlock[] = [];
  projectPillars: ProjectPillar[] = [];
  upcomingEvents: EventCardItem[] = [];
  priorityTasks: PriorityTaskItem[] = [];

  private readonly apiBase = API_URL;

  ngOnInit(): void {
    const tachesUrl = this.isResponsable
      ? `${this.apiBase}/taches`
      : `${this.apiBase}/taches/assigne/${this.currentUser?.id}`;

    forkJoin({
      stats: this.http.get<DashboardStats>(`${this.apiBase}/dashboard/stats`).pipe(
        catchError(err => {
          console.error('Dashboard stats error:', err);
          return of<DashboardStats>({});
        })
      ),
      projets: this.http.get<ProjetSummary[]>(`${this.apiBase}/projets`).pipe(
        catchError(() => of<ProjetSummary[]>([]))
      ),
      taches: this.http.get<TacheSummary[]>(tachesUrl).pipe(
        catchError(() => of<TacheSummary[]>([]))
      ),
      evenements: this.http.get<EvenementSummary[]>(`${this.apiBase}/evenements`).pipe(
        catchError(() => of<EvenementSummary[]>([]))
      )
    }).subscribe(({ stats, projets, taches, evenements }) => {
      this.stats = stats ?? {};
      this.buildTaskStageBlocks(taches);
      this.buildProjectPillars(projets);
      this.buildUpcomingEvents(evenements);
      this.buildPriorityTasks(taches);
      this.loading = false;
    });
  }

  get greeting(): string {
    const h = new Date().getHours();
    return h < 12 ? 'Bonjour' : h < 18 ? 'Bon après-midi' : 'Bonsoir';
  }

  get budgetPercentage(): number {
    if (this.stats.pourcentageBudgetGlobal != null) {
      return this.stats.pourcentageBudgetGlobal;
    }
    const prevu = this.stats.budgetTotalPrevu ?? 0;
    const consomme = this.stats.budgetTotalConsomme ?? 0;
    return prevu > 0 ? (consomme / prevu) * 100 : 0;
  }

  get taskCompletionRate(): number {
    const total = this.stats.nbTaches ?? 0;
    const done = this.stats.nbTachesTerminees ?? 0;
    return total > 0 ? Math.round((done / total) * 100) : 0;
  }

  get totalPrioriteHaute(): number {
    return this.stats.tachesParPriorite?.['HAUTE'] ?? 0;
  }

  navigateTo(route: string, queryParams?: Record<string, string>): void {
    this.router.navigate([route], queryParams ? { queryParams } : undefined);
  }

  formatCurrency(value?: number): string {
    const amount = Math.round(value ?? 0);
    return `${amount.toLocaleString('fr-FR')} DH`;
  }

  formatPercent(value?: number): string {
    const num = value ?? 0;
    return Number.isInteger(num) ? `${num}` : num.toFixed(1);
  }

  private buildTaskStageBlocks(taches: TacheSummary[]): void {
    const defs: Array<{ key: string; label: string; variant: TaskStageBlock['variant'] }> = [
      { key: 'EN_COURS', label: 'En cours', variant: 'olive' },
      { key: 'A_FAIRE', label: 'À faire', variant: 'sage' },
      { key: 'TERMINEE', label: 'Terminées', variant: 'forest' },
      { key: 'A_VALIDER', label: 'À valider', variant: 'lime' }
    ];

    const counts: Record<string, number> = { A_FAIRE: 0, EN_COURS: 0, A_VALIDER: 0, TERMINEE: 0 };
    taches.forEach(t => {
      if (t.statut in counts) counts[t.statut]++;
    });

    const total = taches.length;
    if (total === 0) {
      this.taskStageBlocks = defs.map(d => ({ ...d, count: 0, percentage: 0, flexGrow: 1 }));
      return;
    }

    const nonZero = defs.filter(d => counts[d.key] > 0);
    this.taskStageBlocks = nonZero.map(d => {
      const count = counts[d.key];
      const percentage = Math.round((count / total) * 100);
      return { ...d, count, percentage, flexGrow: Math.max(percentage, 16) };
    });
  }

  private buildProjectPillars(projets: ProjetSummary[]): void {
    const variants: ProjectPillar['variant'][] = ['sage', 'lime', 'mist'];
    const order: Record<string, number> = { EN_COURS: 0, IDEE: 1, TERMINE: 2, SUSPENDU: 3 };

    const sorted = [...projets]
      .sort((a, b) => (order[a.statut] ?? 9) - (order[b.statut] ?? 9))
      .slice(0, 3);

    this.projectPillars = sorted.map((p, idx) => {
      const total = p.nbTaches ?? 0;
      const done = p.nbTachesTerminees ?? 0;
      const pct = total > 0 ? Math.round((done / total) * 100) : (p.statut === 'TERMINE' ? 100 : 0);
      return {
        id: p.id,
        nom: p.nom,
        percentage: pct,
        detail: `${done}/${total} tâche(s)`,
        variant: variants[idx % variants.length]
      };
    });
  }

  private buildUpcomingEvents(evenements: EvenementSummary[]): void {
    const shades: EventCardItem['shade'][] = ['forest', 'lime', 'sage', 'mist'];
    const now = Date.now();

    const upcoming = evenements
      .filter(e => !e.estPasse && new Date(e.dateDebut.replace(' ', 'T')).getTime() >= now - 3600_000)
      .sort((a, b) => new Date(a.dateDebut.replace(' ', 'T')).getTime() - new Date(b.dateDebut.replace(' ', 'T')).getTime())
      .slice(0, 4);

    this.upcomingEvents = upcoming.map((e, idx) => {
      const dt = new Date(e.dateDebut.replace(' ', 'T'));
      const dateStr = dt.toLocaleDateString('fr-FR', { day: '2-digit', month: 'short' });
      const timeStr = dt.toLocaleTimeString('fr-FR', { hour: '2-digit', minute: '2-digit' });
      const cap = e.capaciteMax ? `${e.nbParticipants ?? 0}/${e.capaciteMax}` : `${e.nbParticipants ?? 0} inscrit(s)`;
      return {
        id: e.id,
        nom: e.nom,
        dateLabel: `${dateStr} · ${timeStr}`,
        meta: e.lieu ? `${cap} · ${e.lieu}` : cap,
        shade: shades[idx % shades.length]
      };
    });
  }

  private buildPriorityTasks(taches: TacheSummary[]): void {
    const statusText: Record<string, string> = {
      A_FAIRE: 'À faire',
      EN_COURS: 'En cours',
      A_VALIDER: 'À valider',
      TERMINEE: 'Terminée'
    };
    const prioWeight: Record<string, number> = { HAUTE: 0, MOYENNE: 1, BASSE: 2 };

    const active = [...taches]
      .filter(t => t.statut !== 'TERMINEE')
      .sort((a, b) => {
        if (Boolean(a.estEnRetard) !== Boolean(b.estEnRetard)) return a.estEnRetard ? -1 : 1;
        const pa = prioWeight[a.priorite] ?? 3;
        const pb = prioWeight[b.priorite] ?? 3;
        if (pa !== pb) return pa - pb;
        return (a.dateEcheance || '9999').localeCompare(b.dateEcheance || '9999');
      })
      .slice(0, 4);

    this.priorityTasks = active.map(t => ({
      id: t.id,
      titre: t.titre,
      projetNom: t.projetNom || 'Projet',
      assignee: t.assignePrenom ? `${t.assignePrenom} ${t.assigneNom || ''}`.trim() : 'Non assignée',
      statusLabel: t.estEnRetard ? 'En retard' : (statusText[t.statut] || t.statut),
      dueLabel: t.dateEcheance
        ? new Date(t.dateEcheance).toLocaleDateString('fr-FR', { day: '2-digit', month: 'short' })
        : 'Sans échéance',
      isLate: Boolean(t.estEnRetard),
      isHigh: t.priorite === 'HAUTE'
    }));
  }
}
