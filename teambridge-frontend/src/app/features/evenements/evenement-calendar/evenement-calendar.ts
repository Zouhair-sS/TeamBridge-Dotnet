import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { EvenementDTO, TYPE_EVENEMENT_LABELS } from '../../../core/models/evenement.model';
import { API_URL } from '../../../core/constants/api.constants';

interface CalendarDay { date: Date; events: EvenementDTO[]; isToday: boolean; isCurrentMonth: boolean; }

@Component({
  selector: 'app-evenement-calendar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './evenement-calendar.html',
  styleUrl: './evenement-calendar.scss'
})
export class EvenementCalendar implements OnInit {
  private http = inject(HttpClient);
  evenements: EvenementDTO[] = [];
  currentDate = new Date();
  weeks: CalendarDay[][] = [];
  readonly DAYS = ['Lun', 'Mar', 'Mer', 'Jeu', 'Ven', 'Sam', 'Dim'];
  readonly MONTHS = ['Janvier','Février','Mars','Avril','Mai','Juin','Juillet','Août','Septembre','Octobre','Novembre','Décembre'];
  readonly TYPE_LABELS = TYPE_EVENEMENT_LABELS;

  ngOnInit(): void {
    this.http.get<EvenementDTO[]>(`${API_URL}/evenements`).subscribe({
      next: data => { this.evenements = data; this.buildCalendar(); }
    });
  }

  buildCalendar(): void {
    const year = this.currentDate.getFullYear();
    const month = this.currentDate.getMonth();
    const firstDay = new Date(year, month, 1);
    const lastDay = new Date(year, month + 1, 0);

    let startDay = firstDay.getDay() - 1;
    if (startDay < 0) startDay = 6;

    const days: CalendarDay[] = [];
    const today = new Date();

    for (let i = startDay; i > 0; i--) {
      const d = new Date(year, month, 1 - i);
      days.push({ date: d, events: this.getEventsForDate(d), isToday: false, isCurrentMonth: false });
    }

    for (let d = 1; d <= lastDay.getDate(); d++) {
      const date = new Date(year, month, d);
      days.push({
        date, events: this.getEventsForDate(date),
        isToday: date.toDateString() === today.toDateString(),
        isCurrentMonth: true
      });
    }

    const remaining = 7 - (days.length % 7);
    if (remaining < 7) {
      for (let i = 1; i <= remaining; i++) {
        const d = new Date(year, month + 1, i);
        days.push({ date: d, events: this.getEventsForDate(d), isToday: false, isCurrentMonth: false });
      }
    }

    this.weeks = [];
    for (let i = 0; i < days.length; i += 7) {
      this.weeks.push(days.slice(i, i + 7));
    }
  }

  getEventsForDate(date: Date): EvenementDTO[] {
    return this.evenements.filter(e => {
      const evDate = new Date(e.dateDebut);
      return evDate.getFullYear() === date.getFullYear() &&
             evDate.getMonth() === date.getMonth() &&
             evDate.getDate() === date.getDate();
    });
  }

  prevMonth(): void { this.currentDate = new Date(this.currentDate.getFullYear(), this.currentDate.getMonth() - 1, 1); this.buildCalendar(); }
  nextMonth(): void { this.currentDate = new Date(this.currentDate.getFullYear(), this.currentDate.getMonth() + 1, 1); this.buildCalendar(); }
  goToday(): void { this.currentDate = new Date(); this.buildCalendar(); }

  get monthLabel(): string { return `${this.MONTHS[this.currentDate.getMonth()]} ${this.currentDate.getFullYear()}`; }

  getEventColor(type: string): string {
    return { REUNION: '#0D1C42', FORMATION: '#4A5F8F', SORTIE: '#22396F', MANIFESTATION: '#C98B2B', AUTRE: '#8A92A6' }[type] || '#8A92A6';
  }
}
