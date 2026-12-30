import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../core/services/auth.service';

import { HoverIntent } from '../../shared/directives/hover-intent';
import { API_URL } from '../../core/constants/api.constants';

interface NotificationDTO {
  id: number;
  titre: string;
  message: string;
  type: string;
  lien?: string;
  lu: boolean;
  dateCreation: string;
}

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [CommonModule, RouterModule, HoverIntent],
  templateUrl: './notifications.html',
  styleUrl: './notifications.scss'
})
export class Notifications implements OnInit {
  private http = inject(HttpClient);
  private authService = inject(AuthService);

  notifications: NotificationDTO[] = [];
  loading = true;
  userId = this.authService.getCurrentUser()?.id;

  ngOnInit(): void {
    if (this.userId) {
      this.http.get<NotificationDTO[]>(`${API_URL}/notifications/user/${this.userId}`).subscribe({
        next: d => { this.notifications = d; this.loading = false; },
        error: () => this.loading = false
      });
    }
  }

  markAsRead(id: number): void {
    this.http.put(`${API_URL}/notifications/${id}/lire`, {}).subscribe({
      next: () => {
        const notif = this.notifications.find(n => n.id === id);
        if (notif) notif.lu = true;
      }
    });
  }

  markAllAsRead(): void {
    if (!this.userId) return;
    this.http.put(`${API_URL}/notifications/user/${this.userId}/lire-tout`, {}).subscribe({
      next: () => this.notifications.forEach(n => n.lu = true)
    });
  }

  get unreadCount(): number { return this.notifications.filter(n => !n.lu).length; }

  private readonly TYPES: Record<string, { icon: string; label: string }> = {
    TACHE_ASSIGNEE: { icon: '📌', label: 'Tâche assignée' },
    TACHE_ECHEANCE: { icon: '⏰', label: 'Échéance proche' },
    TACHE_TERMINEE: { icon: '✅', label: 'Tâche terminée' },
    PROJET_NOUVEAU: { icon: '📁', label: 'Nouveau projet' },
    PROJET_TERMINE: { icon: '🏁', label: 'Projet terminé' },
    COMMENTAIRE_NOUVEAU: { icon: '💬', label: 'Nouveau commentaire' },
    MENTION: { icon: '📣', label: 'Mention' },
    RAPPEL: { icon: '🔔', label: 'Rappel' },
  };

  getTypeIcon(type: string): string { return this.TYPES[type]?.icon ?? '🔔'; }
  getTypeLabel(type: string): string { return this.TYPES[type]?.label ?? type; }

  getRelativeTime(date: string): string {
    const min = Math.max(0, Math.round((Date.now() - new Date(date).getTime()) / 60_000));
    if (min < 1) return "à l'instant";
    if (min < 60) return `il y a ${min} min`;
    if (min < 1440) return `il y a ${Math.floor(min / 60)} h`;
    return `il y a ${Math.floor(min / 1440)} j`;
  }

  hoveredId: number | null = null;
  onHoverClose(id: number): void {
    if (this.hoveredId === id) this.hoveredId = null;
  }
}
