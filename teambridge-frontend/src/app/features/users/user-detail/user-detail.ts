import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { User } from '../../../core/models/user';
import { API_URL } from '../../../core/constants/api.constants';

interface UserDetailDTO extends User {
  telephone?: string;
  adresse?: string;
  poste?: string;
  bio?: string;
  dateInscription?: string;
  derniereConnexion?: string;
}

interface EquipeDTO { id: number; nom: string; departement?: string; }
interface ProjetDTO { id: number; nom: string; statut: string; }
interface UserCompetenceDTO { id: number; competenceNom: string; competenceCategorie?: string; niveauLibelle: string; }

@Component({
  selector: 'app-user-detail',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './user-detail.html',
  styleUrl: './user-detail.scss'
})
export class UserDetail implements OnInit {
  private http = inject(HttpClient);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  private readonly API = API_URL;
  user: UserDetailDTO | null = null;
  equipes: EquipeDTO[] = [];
  projets: ProjetDTO[] = [];
  competences: UserCompetenceDTO[] = [];
  loading = true;
  activeTab: 'projets' | 'equipes' | 'competences' = 'projets';

  ngOnInit(): void {
    const id = +this.route.snapshot.params['id'];
    this.http.get<UserDetailDTO>(`${this.API}/users/${id}`).subscribe({
      next: u => {
        this.user = u;
        this.loading = false;
        this.loadRelated(id);
      },
      error: () => { this.loading = false; this.router.navigate(['/users']); }
    });
  }

  loadRelated(id: number): void {
    this.http.get<EquipeDTO[]>(`${this.API}/users/${id}/equipes`).subscribe({ next: d => this.equipes = d });
    this.http.get<ProjetDTO[]>(`${this.API}/users/${id}/projets`).subscribe({ next: d => this.projets = d });
    this.http.get<UserCompetenceDTO[]>(`${this.API}/users/${id}/competences`).subscribe({ next: d => this.competences = d });
  }

  get initials(): string {
    if (!this.user) return 'TB';
    return `${this.user.prenom?.[0] ?? ''}${this.user.nom?.[0] ?? ''}`.toUpperCase();
  }

  getRoleColor(role: string): string {
    return { ADMIN: '#010736', RESPONSABLE: '#C98B2B', MEMBRE: '#22396F' }[role] || '#8A92A6';
  }

  getStatutClass(statut: string): string {
    return { EN_COURS: 'badge-info', TERMINE: 'badge-success', IDEE: 'badge-warning', SUSPENDU: 'badge-danger' }[statut] || 'badge-info';
  }
}
