import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { forkJoin } from 'rxjs';
import { CompetenceDTO } from '../../../core/models/competence.model';
import { AuthService } from '../../../core/services/auth.service';
import { User } from '../../../core/models/user';
import { HoverIntent } from '../../../shared/directives/hover-intent';
import { API_URL } from '../../../core/constants/api.constants';

interface CompetenceDetails {
  utilisateurs: (User & { expert: boolean })[];
  niveaux: { label: string; count: number; percent: number }[];
}

@Component({
  selector: 'app-competence-list',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, HoverIntent],
  templateUrl: './competence-list.html',
  styleUrl: './competence-list.scss'
})
export class CompetenceList implements OnInit {
  private http = inject(HttpClient);
  private authService = inject(AuthService);
  private fb = inject(FormBuilder);

  private readonly API = `${API_URL}/competences`;
  competences: CompetenceDTO[] = [];
  filteredCompetences: CompetenceDTO[] = [];
  categories: string[] = [];
  loading = true;
  search = '';
  selectedCategorie = '';
  showForm = false;
  saving = false;
  editingId: number | null = null;
  isAdmin = this.authService.isAdmin();

  hoveredId: number | null = null;
  details = new Map<number, CompetenceDetails | 'loading' | 'error'>();

  form = this.fb.group({
    nom: ['', [Validators.required, Validators.minLength(2)]],
    description: [''],
    categorie: ['']
  });

  ngOnInit(): void { this.load(); }

  load(): void {
    this.details.clear();
    this.http.get<CompetenceDTO[]>(this.API).subscribe({
      next: data => {
        this.competences = data;
        this.categories = [...new Set(data.map(c => c.categorie).filter(Boolean) as string[])];
        this.applyFilters();
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  applyFilters(): void {
    this.filteredCompetences = this.competences.filter(c => {
      const matchSearch = !this.search || c.nom.toLowerCase().includes(this.search.toLowerCase());
      const matchCat = !this.selectedCategorie || c.categorie === this.selectedCategorie;
      return matchSearch && matchCat;
    });
  }

  openForm(c?: CompetenceDTO): void {
    if (c) { this.editingId = c.id; this.form.patchValue(c); }
    else { this.editingId = null; this.form.reset(); }
    this.showForm = true;
  }

  closeForm(): void { this.showForm = false; this.editingId = null; this.form.reset(); }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    const req = this.editingId
      ? this.http.put<CompetenceDTO>(`${this.API}/${this.editingId}`, this.form.value)
      : this.http.post<CompetenceDTO>(this.API, this.form.value);
    req.subscribe({
      next: () => { this.load(); this.closeForm(); this.saving = false; },
      error: () => this.saving = false
    });
  }

  delete(id: number): void {
    if (!confirm('Supprimer cette compétence ?')) return;
    this.http.delete(`${this.API}/${id}`).subscribe({ next: () => this.load() });
  }

  onHoverOpen(c: CompetenceDTO): void {
    this.hoveredId = c.id;
    if (this.details.has(c.id) && this.details.get(c.id) !== 'error') return;
    this.details.set(c.id, 'loading');

    const url = (niveau: string) => `${this.API}/${c.id}/utilisateurs?niveauMin=${niveau}`;
    forkJoin({
      tous: this.http.get<User[]>(url('DEBUTANT')),
      inter: this.http.get<User[]>(url('INTERMEDIAIRE')),
      confirme: this.http.get<User[]>(url('CONFIRME')),
      expert: this.http.get<User[]>(url('EXPERT')),
    }).subscribe({
      next: ({ tous, inter, confirme, expert }) => {
        const total = tous.length || 1;
        const diff = (a: number, b: number) => Math.max(0, a - b);
        const counts = [
          { label: 'Expert', count: expert.length },
          { label: 'Confirmé', count: diff(confirme.length, expert.length) },
          { label: 'Intermédiaire', count: diff(inter.length, confirme.length) },
          { label: 'Débutant', count: diff(tous.length, inter.length) },
        ];
        const expertIds = new Set(expert.map(u => u.id));
        this.details.set(c.id, {
          niveaux: counts.map(n => ({ ...n, percent: Math.round((n.count / total) * 100) })),
          utilisateurs: tous
            .map(u => ({ ...u, expert: expertIds.has(u.id) }))
            .sort((a, b) => Number(b.expert) - Number(a.expert)),
        });
      },
      error: () => this.details.set(c.id, 'error'),
    });
  }

  onHoverClose(c: CompetenceDTO): void {
    if (this.hoveredId === c.id) this.hoveredId = null;
  }

  loaded(id: number): CompetenceDetails | null {
    const d = this.details.get(id);
    return d && typeof d === 'object' ? d : null;
  }

  getCategoryColor(cat: string): string {
    const colors = ['#0D1C42','#22396F','#4A5F8F','#6B7FA8','#010736','#9E7B2F'];
    let hash = 0;
    for (let i = 0; i < cat.length; i++) hash = cat.charCodeAt(i) + ((hash << 5) - hash);
    return colors[Math.abs(hash) % colors.length];
  }

  get nom() { return this.form.get('nom'); }
}
