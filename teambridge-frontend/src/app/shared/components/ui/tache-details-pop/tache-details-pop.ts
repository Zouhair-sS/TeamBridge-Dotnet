import { Component, computed, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { TacheDTO, StatutTache, PRIORITE_LABELS } from '../../../../core/models/tache.model';

const ETAPES: { key: StatutTache; label: string }[] = [
  { key: 'A_FAIRE', label: 'À faire' },
  { key: 'EN_COURS', label: 'En cours' },
  { key: 'A_VALIDER', label: 'À valider' },
  { key: 'TERMINEE', label: 'Terminée' },
];

const NIVEAU_LABELS: Record<string, string> = {
  DEBUTANT: 'Débutant', INTERMEDIAIRE: 'Intermédiaire', CONFIRME: 'Confirmé', EXPERT: 'Expert',
};

@Component({
  selector: 'app-tache-details-pop',
  standalone: true,
  imports: [DatePipe],
  template: `
    @let t = tache();

    <div class="pop-item" style="--i: 0">
      <div class="pop-title">Avancement</div>
      <div class="pop-steps" [style.--progress]="progress()">
        <div class="pop-steps-line"><i></i></div>
        @for (e of etapes; track e.key; let i = $index) {
          <div class="pop-step" [class.done]="i <= etapeIndex()" [class.current]="i === etapeIndex()"
               [style.--i]="i">
            <span class="pop-step-dot"></span>
            <span class="pop-step-label">{{ e.label }}</span>
          </div>
        }
      </div>
    </div>

    <div class="pop-item pop-kpis" style="--i: 1">
      <div class="pop-kpi">
        <strong [class.text-danger]="t.priorite === 'HAUTE'">{{ prioriteLabel() }}</strong><span>priorité</span>
      </div>
      <div class="pop-kpi">
        @if (t.joursRestants != null && t.statut !== 'TERMINEE') {
          <strong [class.text-danger]="t.joursRestants < 0">{{ abs(t.joursRestants) }}</strong>
          <span>{{ t.joursRestants < 0 ? 'jours de retard' : 'jours restants' }}</span>
        } @else {
          <strong>{{ t.statut === 'TERMINEE' ? '✓' : '—' }}</strong>
          <span>{{ t.statut === 'TERMINEE' ? 'terminée' : 'échéance' }}</span>
        }
      </div>
      <div class="pop-kpi">
        <strong>💬 {{ t.nbCommentaires ?? 0 }} · 📎 {{ t.nbFichiers ?? 0 }}</strong><span>activité</span>
      </div>
    </div>

    @if (t.description) {
      <div class="pop-item" style="--i: 2">
        <div class="pop-title">Description</div>
        <p class="pop-text">{{ t.description }}</p>
      </div>
    }

    @if (t.competencesRequises?.length) {
      <div class="pop-item" style="--i: 3">
        <div class="pop-title">Compétences requises</div>
        <div class="pop-tags">
          @for (c of t.competencesRequises!; track c.id) {
            <span class="pop-tag" [style.--i]="$index"
                  [title]="'Niveau minimum : ' + niveauLabel(c.niveauMinimum)">
              @if (c.priorite === 1) {
                <img src="/icons/expert.png" alt="Prioritaire" class="ui-icon ui-icon--xs" style="margin-right:4px"/>
              }
              {{ c.competenceNom }} · {{ niveauLabel(c.niveauMinimum) }}
            </span>
          }
        </div>
      </div>
    }

    @if (t.commentairesRecents?.length) {
      <div class="pop-item" style="--i: 4">
        <div class="pop-title">Derniers commentaires</div>
        @for (c of t.commentairesRecents!.slice(0, 2); track c.id) {
          <div class="pop-person pop-comment" [style.--i]="$index">
            <div class="pop-avatar">{{ c.auteurPrenom?.[0] }}{{ c.auteurNom?.[0] }}</div>
            <div>
              <div class="pop-person-name">
                {{ c.auteurPrenom }} {{ c.auteurNom }}
                <span class="pop-person-sub">· {{ c.dateCreation | date:'dd/MM HH:mm' }}</span>
              </div>
              <div class="pop-text">{{ c.contenu.length > 110 ? c.contenu.slice(0, 110) + '…' : c.contenu }}</div>
            </div>
          </div>
        }
      </div>
    }

    <div class="pop-item pop-footer" style="--i: 5">
      @if (t.projetNom) { <span>{{ t.projetNom }}</span> }
      @if (t.assigneNom) {
        <span><img src="/icons/user.png" alt="Assigné" class="ui-icon ui-icon--xs"/> {{ t.assignePrenom }} {{ t.assigneNom }}</span>
      } @else {
        <span class="text-danger"><img src="/icons/user.png" alt="Non assignée" class="ui-icon ui-icon--xs"/> Non assignée</span>
      }
      @if (t.dateCreation) {
        <span><img src="/icons/clock.png" alt="Créée" class="ui-icon ui-icon--xs"/> créée le {{ t.dateCreation | date:'dd/MM/yyyy' }}</span>
      }
    </div>
  `,
})
export class TacheDetailsPop {
  readonly tache = input.required<TacheDTO>();

  readonly etapes = ETAPES;
  readonly etapeIndex = computed(() => ETAPES.findIndex(e => e.key === this.tache().statut));
  readonly progress = computed(() => Math.max(0, this.etapeIndex()) / (ETAPES.length - 1));
  readonly prioriteLabel = computed(() => PRIORITE_LABELS[this.tache().priorite] ?? this.tache().priorite);

  niveauLabel(n: string): string { return NIVEAU_LABELS[n] ?? n; }
  abs(n: number): number { return Math.abs(n); }
}
