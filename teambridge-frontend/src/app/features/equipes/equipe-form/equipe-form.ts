import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { EquipeDTO } from '../../../core/models/equipe.model';
import { User } from '../../../core/models/user';
import { API_URL } from '../../../core/constants/api.constants';

@Component({
  selector: 'app-equipe-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './equipe-form.html',
  styleUrl: './equipe-form.scss'
})
export class EquipeForm implements OnInit {
  private fb = inject(FormBuilder);
  private http = inject(HttpClient);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  private readonly API = API_URL;
  isEdit = false;
  equipeId: number | null = null;
  saving = false;
  error = '';
  users: User[] = [];
  selectedMembres: number[] = [];

  form = this.fb.group({
    nom: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
    description: ['', Validators.maxLength(255)],
    departement: ['', Validators.maxLength(50)],
    chefId: [null as number | null]
  });

  ngOnInit(): void {
    this.http.get<User[]>(`${this.API}/users`).subscribe({ next: d => this.users = d });
    this.equipeId = this.route.snapshot.params['id'] ? +this.route.snapshot.params['id'] : null;
    if (this.equipeId) {
      this.isEdit = true;
      this.http.get<EquipeDTO>(`${this.API}/equipes/${this.equipeId}`).subscribe({
        next: e => this.form.patchValue({ nom: e.nom, description: e.description, departement: e.departement, chefId: e.chefId ?? null })
      });
    }
  }

  toggleMembre(id: number): void {
    const idx = this.selectedMembres.indexOf(id);
    idx >= 0 ? this.selectedMembres.splice(idx, 1) : this.selectedMembres.push(id);
  }
  isMembre(id: number): boolean { return this.selectedMembres.includes(id); }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    const payload = { ...this.form.value, membresIds: this.selectedMembres };
    const req = this.isEdit
      ? this.http.put<EquipeDTO>(`${this.API}/equipes/${this.equipeId}`, payload)
      : this.http.post<EquipeDTO>(`${this.API}/equipes`, payload);
    req.subscribe({
      next: () => this.router.navigate(['/equipes']),
      error: err => { this.saving = false; this.error = err.error?.message || 'Erreur lors de la sauvegarde.'; }
    });
  }

  get nom() { return this.form.get('nom'); }
}
