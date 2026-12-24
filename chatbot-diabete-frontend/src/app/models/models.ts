export type MessageRole = 'USER' | 'BOT';

export interface AuthResult {
  patientId: string;
  telephone: string;
  typeDiabete: string;
  role: string;
  token: string;
}

export interface LoginRequest {
  telephone: string;
  password: string;
}

export interface RegisterPatientRequest {
  telephone: string;
  password: string;
  sexe: string;
  typeDiabete: string;
  age?: number | null;
  dateDiagnostic?: string | null;
  poids?: number | null;
  taille?: number | null;
  firstName?: string;
  lastName?: string;
}

export interface UpdateProfileRequest {
  sexe?: string;
  typeDiabete?: string;
  age?: number | null;
  dateDiagnostic?: string | null;
  poids?: number | null;
  taille?: number | null;
}

export interface PatientProfile {
  id: string;
  telephone: string;
  email?: string | null;
  sexe: string;
  typeDiabete: string;
  age?: number | null;
  dateDiagnostic?: string | null;
  poids?: number | null;
  taille?: number | null;
  role: string;
  createdAt: string;
  firstName?: string;
  lastName?: string;
}

export interface ChatRequest {
  question: string;
  sessionId?: string | null;
}

export interface ChatResult {
  sessionId: string;
  reponse: string;
  intention: string;
  categories: string[];
  confiance: number;
  emergency: boolean;
  sources: string[];
  timestamp: string;
}

export interface ChatMessage {
  id: string;
  role: MessageRole;
  content: string;
  createdAt: Date;
  intention?: string;
  categories?: string[];
  emergency?: boolean;
  sources?: string[];
  confidence?: number;
}

/** Conversation telle que renvoyée par l'API : les dates sont encore du texte. */
export interface ConversationDto {
  id: string;
  createdAt: string;
  messages: { id: string; role: MessageRole; content: string; createdAt: string }[];
}

export interface Conversation {
  id: string;
  title?: string;
  createdAt: Date;
  messages: ChatMessage[];
}

export interface Treatment {
  id: string;
  medicamentNom: string;
  medicamentType: 'insuline' | 'comprime' | 'injectable';
  dosage: string;
  uniteDosage: string;
  frequence: string;
  heuresPrises: string[];
  dateDebut: string;
  dateFin: string | null;
  prescripteur: string;
  notes: string;
}
