import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { EvenementDTO } from '../../../core/models/evenement.model';
import { ProjetDTO } from '../../../core/models/projet.model';
import { API_URL } from '../../../core/constants/api.constants';

@Component({
  selector: 'app-evenement-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './evenement-form.html',
  styleUrl: './evenement-form.scss'
})
export class EvenementForm implements OnInit {
  private fb = inject(FormBuilder);
  private http = inject(HttpClient);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  private readonly API = API_URL;
  isEdit = false;
  evenementId: number | null = null;
  saving = false;
  error = '';
  projets: ProjetDTO[] = [];

  form = this.fb.group({
    nom: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
    type: ['REUNION', Validators.required],
    dateDebut: ['', Validators.required],
    dateFin: ['', Validators.required],
    lieu: ['', Validators.maxLength(200)],
    description: ['', Validators.maxLength(1000)],
    capaciteMax: [null as number | null],
    projetId: [null as number | null]
  });

  ngOnInit(): void {
    this.http.get<ProjetDTO[]>(`${this.API}/projets`).subscribe({ next: d => this.projets = d });
    this.evenementId = this.route.snapshot.params['id'] ? +this.route.snapshot.params['id'] : null;
    if (this.evenementId) {
      this.isEdit = true;
      this.http.get<EvenementDTO>(`${this.API}/evenements/${this.evenementId}`).subscribe({
        next: e => this.form.patchValue({ ...e, projetId: e.projetId ?? null })
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    const req = this.isEdit
      ? this.http.put<EvenementDTO>(`${this.API}/evenements/${this.evenementId}`, this.form.value)
      : this.http.post<EvenementDTO>(`${this.API}/evenements`, this.form.value);
    req.subscribe({
      next: () => this.router.navigate(['/evenements']),
      error: err => { this.saving = false; this.error = err.error?.message || 'Erreur lors de la sauvegarde.'; }
    });
  }

  get nom() { return this.form.get('nom'); }
  get dateDebut() { return this.form.get('dateDebut'); }
  get dateFin() { return this.form.get('dateFin'); }
}
