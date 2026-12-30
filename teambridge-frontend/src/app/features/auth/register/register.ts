import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';

function passwordsMatch(ctrl: AbstractControl) {
  const p = ctrl.get('password');
  const c = ctrl.get('confirmPassword');
  if (p && c && p.value !== c.value) { c.setErrors({ mismatch: true }); }
  return null;
}

import { AuthHeroAnim } from '../../../shared/components/ui/auth-hero-anim/auth-hero-anim';
import { API_URL } from '../../../core/constants/api.constants';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, AuthHeroAnim],
  templateUrl: './register.html',
  styleUrl: './register.scss'
})
export class Register {
  private fb = inject(FormBuilder);
  private http = inject(HttpClient);
  private router = inject(Router);

  form = this.fb.group({
    prenom: ['', [Validators.required, Validators.minLength(2)]],
    nom:    ['', [Validators.required, Validators.minLength(2)]],
    email:  ['', [Validators.required, Validators.email]],
    password:        ['', [Validators.required, Validators.minLength(6)]],
    confirmPassword: ['', Validators.required],
    acceptCgu: [false, Validators.requiredTrue]
  }, { validators: passwordsMatch });

  loading = false;
  error = '';
  success = false;

  get prenom()          { return this.form.get('prenom'); }
  get nom()             { return this.form.get('nom'); }
  get email()           { return this.form.get('email'); }
  get password()        { return this.form.get('password'); }
  get confirmPassword() { return this.form.get('confirmPassword'); }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading = true;
    this.error   = '';

    const { confirmPassword, acceptCgu, ...payload } = this.form.value;

    this.http.post<any>(`${API_URL}/users`, { ...payload, role: 'MEMBRE' }).subscribe({
      next: () => {
        this.loading = false;
        this.success = true;
        setTimeout(() => this.router.navigate(['/auth/login']), 2500);
      },
      error: (err) => {
        this.loading = false;
        this.error = err.error?.message || 'Une erreur est survenue. Réessayez.';
      }
    });
  }
}
