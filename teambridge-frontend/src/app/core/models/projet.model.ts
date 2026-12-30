import { User } from './user';

export type StatutProjet = 'IDEE' | 'EN_COURS' | 'TERMINE' | 'SUSPENDU';

export interface ProjetDTO {
  id: number;
  nom: string;
  description?: string;
  dateDebut?: string;
  dateFinPrevue?: string;
  budgetPrevu?: number;
  budgetConsomme?: number;
  pourcentageBudget?: number;
  responsableNom?: string;
  responsableId?: number;
  equipeNom?: string;
  equipeId?: number;
  statut: StatutProjet;
  nbTaches?: number;
  nbTachesTerminees?: number;
  nbParticipants?: number;
  participants?: User[];
  estEnRetard?: boolean;
}

export const STATUT_PROJET_LABELS: Record<StatutProjet, string> = {
  IDEE: 'Idée',
  EN_COURS: 'En cours',
  TERMINE: 'Terminé',
  SUSPENDU: 'Suspendu'
};
