export interface CompetenceDTO {
  id: number;
  nom: string;
  description?: string;
  categorie?: string;
  nbUtilisateurs?: number;
}

export interface CompetenceCreateRequest {
  nom: string;
  description?: string;
  categorie?: string;
}
