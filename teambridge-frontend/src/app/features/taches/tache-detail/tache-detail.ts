import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { TacheDTO, StatutTache, STATUT_TACHE_LABELS, PRIORITE_LABELS } from '../../../core/models/tache.model';
import { CommentaireDTO } from '../../../core/models/commentaire.model';
import { AuthService } from '../../../core/services/auth.service';
import { API_URL } from '../../../core/constants/api.constants';

@Component({
  selector: 'app-tache-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './tache-detail.html',
  styleUrl: './tache-detail.scss',
})
export class TacheDetail implements OnInit {
  private http = inject(HttpClient);
  private route = inject(ActivatedRoute);
  private auth = inject(AuthService);

  private readonly API = API_URL;
  readonly user = this.auth.getCurrentUser();
  readonly isResponsable = this.auth.isResponsable();

  readonly STATUT_LABELS = STATUT_TACHE_LABELS;
  readonly PRIORITE_LABELS = PRIORITE_LABELS;

  tacheId!: number;
  tache: TacheDTO | null = null;
  commentaires: CommentaireDTO[] = [];
  loading = true;
  error = '';

  nouveauCommentaire = '';
  sending = false;

  replyToId: number | null = null;
  replyText = '';

  ngOnInit(): void {
    this.tacheId = +this.route.snapshot.params['id'];
    this.loadTache();
    this.loadCommentaires();
  }

  loadTache(): void {
    this.loading = true;
    this.http.get<TacheDTO>(`${this.API}/taches/${this.tacheId}`).subscribe({
      next: (t) => { this.tache = t; this.loading = false; },
      error: () => { this.error = 'Tâche introuvable.'; this.loading = false; },
    });
  }

  loadCommentaires(): void {
    this.http.get<CommentaireDTO[]>(`${this.API}/commentaires/tache/${this.tacheId}`).subscribe({
      next: (list) => { this.commentaires = list ?? []; },
      error: () => { this.commentaires = []; },
    });
  }

  get totalCommentaires(): number {
    const count = (list: CommentaireDTO[]): number =>
      list.reduce((n, c) => n + 1 + count(c.reponses ?? []), 0);
    return count(this.commentaires);
  }

  ajouterCommentaire(): void {
    const contenu = this.nouveauCommentaire.trim();
    if (!contenu || !this.user || this.sending) return;
    this.sending = true;
    this.http.post<CommentaireDTO>(
      `${this.API}/commentaires/tache/${this.tacheId}?auteurId=${this.user.id}`,
      { contenu },
    ).subscribe({
      next: () => { this.nouveauCommentaire = ''; this.sending = false; this.loadCommentaires(); },
      error: () => { this.error = "Impossible d'ajouter le commentaire."; this.sending = false; },
    });
  }

  ouvrirReponse(c: CommentaireDTO): void {
    this.replyToId = this.replyToId === c.id ? null : c.id;
    this.replyText = '';
  }

  envoyerReponse(parent: CommentaireDTO): void {
    const contenu = this.replyText.trim();
    if (!contenu || !this.user || this.sending) return;
    this.sending = true;
    this.http.post<CommentaireDTO>(
      `${this.API}/commentaires/${parent.id}/repondre?auteurId=${this.user.id}`,
      { contenu },
    ).subscribe({
      next: () => { this.replyToId = null; this.replyText = ''; this.sending = false; this.loadCommentaires(); },
      error: () => { this.error = "Impossible d'envoyer la réponse."; this.sending = false; },
    });
  }

  supprimer(c: CommentaireDTO): void {
    if (!this.peutSupprimer(c) || !this.user) return;
    this.http.delete(`${this.API}/commentaires/${c.id}?userId=${this.user.id}`).subscribe({
      next: () => this.loadCommentaires(),
      error: () => { this.error = 'Suppression impossible.'; },
    });
  }

  peutSupprimer(c: CommentaireDTO): boolean {
    return !!this.user && (c.auteurId === this.user.id || this.auth.isAdmin());
  }

  statutBadge(statut: StatutTache): string {
    return { A_FAIRE: 'badge-info', EN_COURS: 'badge-warning', A_VALIDER: 'badge-primary', TERMINEE: 'badge-success' }[statut] ?? 'badge-info';
  }

  prioriteBadge(priorite: string): string {
    return { HAUTE: 'badge-danger', MOYENNE: 'badge-warning', BASSE: 'badge-info' }[priorite] ?? 'badge-info';
  }

  initiales(c: CommentaireDTO): string {
    return `${c.auteurPrenom?.[0] ?? ''}${c.auteurNom?.[0] ?? ''}`.toUpperCase();
  }

  private readonly MOIS = ['janv.', 'févr.', 'mars', 'avr.', 'mai', 'juin',
    'juil.', 'août', 'sept.', 'oct.', 'nov.', 'déc.'];

  formatDate(date?: string): string {
    if (!date) return '';
    const m = date.match(/(\d{4})-(\d{2})-(\d{2})[ T](\d{2}):(\d{2})/);
    if (!m) return date;
    const [, annee, mois, jour, h, min] = m;
    return `${+jour} ${this.MOIS[+mois - 1]} ${annee} à ${h}:${min}`;
  }
}
