export interface CommentaireDTO {
  id: number;
  contenu: string;
  dateCreation: string;
  auteurId?: number;
  auteurNom?: string;
  auteurPrenom?: string;
  auteurPhotoUrl?: string;
  parentId?: number;
  reponses?: CommentaireDTO[];
}

export interface CommentaireCreateRequest {
  contenu: string;
  parentId?: number;
}
