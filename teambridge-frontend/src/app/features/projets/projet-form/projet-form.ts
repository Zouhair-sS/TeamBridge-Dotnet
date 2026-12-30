import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';
import { API_URL } from '../../../core/constants/api.constants';

interface UserDTO { id: number; nom: string; prenom: string; role: string; }
interface EquipeDTO { id: number; nom: string; }

@Component({
  selector: 'app-projet-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './projet-form.html',
  styleUrl: './projet-form.scss'
})
export class ProjetForm implements OnInit {
  private fb     = inject(FormBuilder);
  private http   = inject(HttpClient);
  private router = inject(Router);
  private route  = inject(ActivatedRoute);
  private auth   = inject(AuthService);

  private readonly API = API_URL;

  isEdit  = false;
  projetId: number | null = null;
  saving  = false;
  error   = '';
  users:  UserDTO[]  = [];
  equipes: EquipeDTO[] = [];

  form = this.fb.group({
    nom:          ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
    description:  ['', Validators.maxLength(1000)],
    statut:       ['EN_COURS'],
    responsableId:[null as number | null, Validators.required],
    equipeId:     [null as number | null],
    dateDebut:    [''],
    dateFinPrevue:[''],
    budgetPrevu:  [null as number | null, [Validators.min(0)]],
    budgetConsomme:[null as number | null, [Validators.min(0)]]
  });

  ngOnInit(): void {
    this.http.get<UserDTO[]>(`${this.API}/users`).subscribe({ next: d => this.users = d });
    this.http.get<EquipeDTO[]>(`${this.API}/equipes`).subscribe({ next: d => this.equipes = d });

    const idParam = this.route.snapshot.params['id'];
    this.projetId = idParam ? +idParam : null;

    if (this.projetId) {
      this.isEdit = true;
      this.http.get<any>(`${this.API}/projets/${this.projetId}`).subscribe({
        next: p => this.form.patchValue({
          nom: p.nom,
          description: p.description ?? '',
          statut: p.statut ?? 'EN_COURS',
          responsableId: p.responsableId ?? null,
          equipeId: p.equipeId ?? null,
          dateDebut: p.dateDebut ?? '',
          dateFinPrevue: p.dateFinPrevue ?? '',
          budgetPrevu: p.budgetPrevu ?? null,
          budgetConsomme: p.budgetConsomme ?? null
        })
      });
    } else {
      const current = this.auth.getCurrentUser();
      if (current) this.form.patchValue({ responsableId: current.id });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    this.error  = '';

    const raw = this.form.value;
    const payload: any = {
      nom:           raw.nom,
      description:   raw.description || null,
      statut:        raw.statut,
      responsableId: raw.responsableId,
      equipeId:      raw.equipeId || null,
      dateDebut:     raw.dateDebut || null,
      dateFinPrevue: raw.dateFinPrevue || null,
      budgetPrevu:   raw.budgetPrevu || null,
      budgetConsomme: raw.budgetConsomme ?? null
    };

    const req = this.isEdit
      ? this.http.put<any>(`${this.API}/projets/${this.projetId}`, payload)
      : this.http.post<any>(`${this.API}/projets`, payload);

    req.subscribe({
      next: () => this.router.navigate(['/projets']),
      error: err => {
        this.saving = false;
        this.error = err.error?.message || 'Erreur lors de la sauvegarde.';
      }
    });
  }

  get nom() { return this.form.get('nom'); }
  get responsableId() { return this.form.get('responsableId'); }
}
