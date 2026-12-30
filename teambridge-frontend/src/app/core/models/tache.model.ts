export type Priorite = 'BASSE' | 'MOYENNE' | 'HAUTE';
export type StatutTache = 'A_FAIRE' | 'EN_COURS' | 'A_VALIDER' | 'TERMINEE';

export interface TacheDTO {
  id: number;
  titre: string;
  description?: string;
  dateEcheance?: string;
  priorite: Priorite;
  statut: StatutTache;
  projetId?: number;
  projetNom?: string;
  assigneId?: number;
  assigneNom?: string;
  assignePrenom?: string;
  dateCreation?: string;
  nbCommentaires?: number;
  estEnRetard?: boolean;
  joursRestants?: number;
  nbFichiers?: number;
  commentairesRecents?: CommentaireApercu[];
  competencesRequises?: CompetenceRequiseApercu[];
}

export interface CommentaireApercu {
  id: number;
  contenu: string;
  dateCreation: string;
  auteurId?: number;
  auteurNom?: string;
  auteurPrenom?: string;
}

export interface CompetenceRequiseApercu {
  id: number;
  competenceId: number;
  competenceNom: string;
  competenceCategorie?: string;
  niveauMinimum: 'DEBUTANT' | 'INTERMEDIAIRE' | 'CONFIRME' | 'EXPERT';
  priorite?: number;
}

export interface TacheCreateRequest {
  titre: string;
  description?: string;
  dateEcheance?: string;
  priorite?: Priorite;
  statut?: StatutTache;
  projetId: number;
  assigneId?: number;
}

export const STATUT_TACHE_LABELS: Record<StatutTache, string> = {
  A_FAIRE: 'À faire',
  EN_COURS: 'En cours',
  A_VALIDER: 'À valider',
  TERMINEE: 'Terminée'
};

export const PRIORITE_LABELS: Record<Priorite, string> = {
  BASSE: 'Basse',
  MOYENNE: 'Moyenne',
  HAUTE: 'Haute'
};
