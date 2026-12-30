import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { TacheDTO } from '../../../core/models/tache.model';
import { ProjetDTO } from '../../../core/models/projet.model';
import { API_URL } from '../../../core/constants/api.constants';

interface MembreDTO {
  id: number;
  nom: string;
  prenom: string;
  email: string;
  poste?: string;
  role?: string;
}

@Component({
  selector: 'app-tache-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './tache-form.html',
  styleUrl: './tache-form.scss'
})
export class TacheForm implements OnInit {
  private fb     = inject(FormBuilder);
  private http   = inject(HttpClient);
  private router = inject(Router);
  private route  = inject(ActivatedRoute);

  private readonly API = API_URL;

  isEdit   = false;
  tacheId: number | null = null;
  loading  = false;
  saving   = false;
  error    = '';

  projets: ProjetDTO[]  = [];
  membres: MembreDTO[]  = [];
  membresLoading        = false;

  form = this.fb.group({
    titre:       ['', [Validators.required, Validators.minLength(3), Validators.maxLength(150)]],
    description: ['', Validators.maxLength(1000)],
    dateEcheance:[''],
    priorite:    ['MOYENNE'],
    statut:      ['A_FAIRE'],
    projetId:    [null as number | null, Validators.required],
    assigneId:   [null as number | null]
  });

  ngOnInit(): void {
    this.loadProjets();

    this.tacheId = this.route.snapshot.params['id']
      ? +this.route.snapshot.params['id'] : null;

    if (this.tacheId) {
      this.isEdit = true;
      this.loadTache(this.tacheId);
    }

    this.form.get('projetId')!.valueChanges.subscribe(projetId => {
      this.membres = [];
      this.form.patchValue({ assigneId: null }, { emitEvent: false });
      if (projetId) {
        this.loadMembres(projetId);
      }
    });
  }

  loadProjets(): void {
    this.http.get<ProjetDTO[]>(`${this.API}/projets`).subscribe({
      next: d => this.projets = d
    });
  }

  loadMembres(projetId: number): void {
    this.membresLoading = true;
    this.http.get<MembreDTO[]>(`${this.API}/projets/${projetId}/membres`).subscribe({
      next: d => { this.membres = d; this.membresLoading = false; },
      error: () => { this.membresLoading = false; }
    });
  }

  loadTache(id: number): void {
    this.loading = true;
    this.http.get<TacheDTO>(`${this.API}/taches/${id}`).subscribe({
      next: t => {
        this.form.patchValue({
          ...t,
          projetId:  t.projetId  ?? null,
          assigneId: t.assigneId ?? null
        });
        if (t.projetId) {
          this.loadMembres(t.projetId);
        }
        this.loading = false;
      },
      error: () => { this.loading = false; this.error = 'Tâche introuvable.'; }
    });
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    const payload = this.form.value;
    const req = this.isEdit
      ? this.http.put<TacheDTO>(`${this.API}/taches/${this.tacheId}`, payload)
      : this.http.post<TacheDTO>(`${this.API}/taches`, payload);

    req.subscribe({
      next: () => this.router.navigate(['/taches']),
      error: err => {
        this.saving = false;
        this.error = err.error?.message || 'Erreur lors de la sauvegarde.';
      }
    });
  }

  get titre()    { return this.form.get('titre'); }
  get projetId() { return this.form.get('projetId'); }
}
