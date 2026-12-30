import { User } from './user';

export type TypeEvenement = 'REUNION' | 'FORMATION' | 'SORTIE' | 'MANIFESTATION' | 'AUTRE';

export interface EvenementDTO {
  id: number;
  nom: string;
  type: TypeEvenement;
  dateDebut: string;
  dateFin: string;
  lieu?: string;
  description?: string;
  capaciteMax?: number;
  projetId?: number;
  projetNom?: string;
  nbParticipants?: number;
  participantsRecents?: User[];
  estComplet?: boolean;
  estPasse?: boolean;
}

export interface EvenementCreateRequest {
  nom: string;
  type: TypeEvenement;
  dateDebut: string;
  dateFin: string;
  lieu?: string;
  description?: string;
  capaciteMax?: number;
  projetId?: number;
  participantsIds?: number[];
}

export const TYPE_EVENEMENT_LABELS: Record<TypeEvenement, string> = {
  REUNION: 'Réunion',
  FORMATION: 'Formation',
  SORTIE: 'Sortie',
  MANIFESTATION: 'Manifestation',
  AUTRE: 'Autre'
};
