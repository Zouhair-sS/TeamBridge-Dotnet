import { User } from './user';

export interface EquipeDTO {
  id: number;
  nom: string;
  description?: string;
  departement?: string;
  dateCreation?: string;
  chefId?: number;
  chefNom?: string;
  chefPrenom?: string;
  nbMembres?: number;
  nbProjets?: number;
  membresRecents?: User[];
}

export interface EquipeCreateRequest {
  nom: string;
  description?: string;
  departement?: string;
  chefId?: number;
  membresIds?: number[];
}
