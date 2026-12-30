export type Role = 'ADMIN' | 'RESPONSABLE' | 'MEMBRE';

export interface User {
  id: number;
  email: string;
  nom: string;
  prenom: string;
  telephone?: string;
  adresse?: string;
  photoUrl?: string;
  poste?: string;
  bio?: string;
  role: Role;
  dateInscription?: string;
  derniereConnexion?: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
  type: string;
  userId: number;
  email: string;
  nom: string;
  prenom: string;
  role: Role;
  photoUrl?: string;
}

