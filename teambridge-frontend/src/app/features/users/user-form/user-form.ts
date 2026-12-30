import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { API_URL } from '../../../core/constants/api.constants';

@Component({
  selector: 'app-user-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './user-form.html',
  styleUrl: './user-form.scss'
})
export class UserForm implements OnInit {
  private fb     = inject(FormBuilder);
  private http   = inject(HttpClient);
  private router = inject(Router);
  private route  = inject(ActivatedRoute);

  private readonly API = `${API_URL}/users`;
  isEdit  = false;
  userId: number | null = null;
  saving  = false;
  success = false;
  error   = '';

  form = this.fb.group({
    nom:       ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
    prenom:    ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
    email:     ['', [Validators.required, Validators.email, Validators.maxLength(100)]],
    password:  ['', [Validators.minLength(6)]],
    telephone: [''],
    adresse:   [''],
    poste:     [''],
    bio:       [''],
    role:      ['MEMBRE', Validators.required]
  });

  ngOnInit(): void {
    const idParam = this.route.snapshot.params['id'];
    this.userId   = idParam ? +idParam : null;

    if (this.userId) {
      this.isEdit = true;
      this.form.get('password')?.clearValidators();
      this.form.get('password')?.updateValueAndValidity();

      this.http.get<any>(`${this.API}/${this.userId}`).subscribe({
        next: u => this.form.patchValue({
          nom:       u.nom       || '',
          prenom:    u.prenom    || '',
          email:     u.email     || '',
          telephone: u.telephone || '',
          adresse:   u.adresse   || '',
          poste:     u.poste     || '',
          bio:       u.bio       || '',
          role:      u.role      || 'MEMBRE'
        }),
        error: () => this.error = 'Impossible de charger les données.'
      });
    } else {
      this.form.get('password')?.setValidators([Validators.required, Validators.minLength(6)]);
      this.form.get('password')?.updateValueAndValidity();
    }
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    this.error  = '';

    const raw = this.form.value;
    const payload: any = {
      nom:       raw.nom?.trim(),
      prenom:    raw.prenom?.trim(),
      email:     raw.email?.trim(),
      telephone: raw.telephone?.trim() || null,
      adresse:   raw.adresse?.trim()   || null,
      poste:     raw.poste?.trim()     || null,
      bio:       raw.bio?.trim()       || null,
      role:      raw.role
    };

    if (raw.password && raw.password.trim() !== '') {
      payload.password = raw.password;
    }

    const req = this.isEdit
      ? this.http.put<any>(`${this.API}/${this.userId}`, payload)
      : this.http.post<any>(this.API, payload);

    req.subscribe({
      next: (res) => {
        this.saving  = false;
        this.success = true;
        setTimeout(() => {
          const id = res?.id || this.userId;
          this.router.navigate(id ? ['/users', id] : ['/users']);
        }, 1200);
      },
      error: err => {
        this.saving = false;
        this.error  = err.error?.message || 'Erreur lors de la sauvegarde.';
      }
    });
  }

  get nom()      { return this.form.get('nom'); }
  get prenom()   { return this.form.get('prenom'); }
  get email()    { return this.form.get('email'); }
  get password() { return this.form.get('password'); }
}
