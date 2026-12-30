import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterModule } from '@angular/router';
import { AuthService } from './core/services/auth.service';
import { Sidebar } from './shared/components/layout/sidebar/sidebar';
import { Navbar } from './shared/components/layout/navbar/navbar';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterModule, Sidebar, Navbar],
  template: `
    @if (currentUser$ | async) {
      <div class="app-layout">
        <app-sidebar></app-sidebar>
        <div class="main-content">
          <app-navbar></app-navbar>
          <main class="page-content">
            <router-outlet></router-outlet>
          </main>
        </div>
      </div>
    } @else {
      <router-outlet></router-outlet>
    }
  `,
  styles: [`:host { display: block; height: 100vh; overflow: hidden; }`]
})
export class App {
  currentUser$ = inject(AuthService).currentUser$;
}
