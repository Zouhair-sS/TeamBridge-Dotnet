import { Component, HostListener, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';
import { API_URL } from '../../../core/constants/api.constants';

interface CompetenceDTO { id: number; nom: string; categorie?: string; }
interface UserCompetenceDTO {
  id: number;
  competenceId: number;
  competenceNom: string;
  competenceCategorie?: string;
  niveauLibelle: string;
  niveau: string;
  anneesExperience?: number;
}

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  templateUrl: './profile.html',
  styleUrl: './profile.scss'
})
export class Profile implements OnInit {
  private authService = inject(AuthService);
  private http = inject(HttpClient);
  private fb   = inject(FormBuilder);

  private readonly API = API_URL;

  currentUser    = this.authService.getCurrentUser();
  successMessage = '';
  errorMessage   = '';
  loading        = false;

  userCompetences: UserCompetenceDTO[] = [];
  allCompetences: CompetenceDTO[]      = [];
  selectedCompetenceId: number | null  = null;
  selectedNiveau                       = 1;
  anneesExperience: number | null      = null;
  competenceLoading                    = false;

  showCompetenceModal = false;
  compError = '';

  readonly NIVEAUX = [
    { value: 1, label: 'Débutant' },
    { value: 2, label: 'Intermédiaire' },
    { value: 3, label: 'Confirmé' },
    { value: 4, label: 'Expert' }
  ];

  profileForm = this.fb.group({
    nom:       ['', [Validators.required, Validators.minLength(2)]],
    prenom:    ['', [Validators.required, Validators.minLength(2)]],
    email:     ['', [Validators.required, Validators.email]],
    telephone: [''],
    poste:     [''],
    bio:       ['']
  });

  ngOnInit(): void {
    if (!this.currentUser?.id) return;

    this.http.get<any>(`${this.API}/users/${this.currentUser.id}`).subscribe({
      next: u => this.profileForm.patchValue({
        nom: u.nom ?? '', prenom: u.prenom ?? '',
        email: u.email ?? '', telephone: u.telephone ?? '',
        poste: u.poste ?? '', bio: u.bio ?? ''
      }),
      error: () => this.profileForm.patchValue({
        nom: this.currentUser?.nom ?? '',
        prenom: this.currentUser?.prenom ?? '',
        email: this.currentUser?.email ?? ''
      })
    });

    this.loadUserCompetences();
    this.http.get<CompetenceDTO[]>(`${this.API}/competences`).subscribe({
      next: d => this.allCompetences = d
    });
  }

  loadUserCompetences(): void {
    if (!this.currentUser?.id) return;
    this.http.get<UserCompetenceDTO[]>(`${this.API}/users/${this.currentUser.id}/competences`).subscribe({
      next: d => this.userCompetences = d
    });
  }

  addCompetence(): void {
    if (!this.selectedCompetenceId || !this.currentUser?.id) return;
    this.competenceLoading = true;
    let url = this.API + '/users/' + this.currentUser.id + '/competences/' + this.selectedCompetenceId
      + '?niveau=' + this.selectedNiveau;
    if (this.anneesExperience) {
      url += '&anneesExperience=' + this.anneesExperience;
    }

    this.http.post(url, {}).subscribe({
      next: () => {
        this.competenceLoading = false;
        this.showCompetenceModal = false;
        this.selectedCompetenceId = null;
        this.anneesExperience = null;
        this.loadUserCompetences();
        this.successMessage = 'Compétence ajoutée !';
        setTimeout(() => this.successMessage = '', 3000);
      },
      error: err => {
        this.competenceLoading = false;
        this.compError = err.error?.message || 'Erreur lors de l\'ajout.';
      }
    });
  }

  removeCompetence(competenceId: number): void {
    if (!this.currentUser?.id) return;
    this.http.delete(`${this.API}/users/${this.currentUser.id}/competences/${competenceId}`).subscribe({
      next: () => {
        this.loadUserCompetences();
        this.successMessage = 'Compétence retirée.';
        setTimeout(() => this.successMessage = '', 3000);
      }
    });
  }

  get availableCompetences(): CompetenceDTO[] {
    const existing = new Set(this.userCompetences.map(uc => uc.competenceId));
    return this.allCompetences.filter(c => !existing.has(c.id));
  }

  updateProfile(): void {
    if (this.profileForm.invalid) { this.profileForm.markAllAsTouched(); return; }
    this.loading = true;
    this.successMessage = '';
    this.errorMessage   = '';

    this.http.put<any>(`${this.API}/users/${this.currentUser?.id}`, this.profileForm.value).subscribe({
      next: () => {
        this.loading = false;
        this.successMessage = 'Profil mis à jour avec succès !';
        setTimeout(() => this.successMessage = '', 4000);
      },
      error: err => {
        this.loading = false;
        this.errorMessage = err.error?.message || 'Erreur lors de la mise à jour.';
        setTimeout(() => this.errorMessage = '', 5000);
      }
    });
  }

  openCompetenceModal(): void {
    this.selectedCompetenceId = null;
    this.selectedNiveau = 1;
    this.anneesExperience = null;
    this.compError = '';
    this.showCompetenceModal = true;
  }
  closeCompetenceModal(): void {
    if (!this.competenceLoading) this.showCompetenceModal = false;
  }

  @HostListener('document:keydown.escape')
  onEscape(): void {
    this.closeCompetenceModal();
  }

  get userInitials(): string {
    const u = this.currentUser;
    if (!u) return 'TB';
    return ((u.prenom?.[0] ?? '') + (u.nom?.[0] ?? '')).toUpperCase();
  }
}
