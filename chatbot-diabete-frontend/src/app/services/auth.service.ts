import { Injectable, computed, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, catchError, map, of, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  AuthResult,
  LoginRequest,
  PatientProfile,
  RegisterPatientRequest,
  UpdateProfileRequest,
} from '../models/models';
import { ChatbotService } from './chatbot.service';

const TOKEN_KEY = 'diabetecare_token';
const PATIENT_KEY = 'diabetecare_patient';

const EMPTY_PATIENT: PatientProfile = {
  id: '',
  telephone: '',
  sexe: '',
  typeDiabete: '',
  role: 'patient',
  createdAt: '',
  firstName: 'Patient',
  lastName: '',
};

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiUrl = environment.apiUrl;

  private readonly token = signal<string | null>(localStorage.getItem(TOKEN_KEY));
  private readonly patient = signal<PatientProfile | null>(this.readStoredPatient());
  private readonly backendOnline = signal(false);

  readonly currentPatient = computed(() => this.patient() ?? EMPTY_PATIENT);
  readonly isBackendOnline = this.backendOnline.asReadonly();

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router,
    private readonly chatbot: ChatbotService
  ) {}

  /**
   * À appeler au démarrage de l'application, pas dans le constructeur : l'intercepteur HTTP
   * injecte AuthService, qui doit donc être entièrement créé avant la première requête.
   */
  initialize(): void {
    this.checkHealth().subscribe();
    if (this.isLoggedIn()) {
      this.refreshProfile();
    }
  }

  login(credentials: LoginRequest): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.apiUrl}/auth/login`, credentials).pipe(
      tap((result) => this.startSession(result))
    );
  }

  register({ firstName, lastName, ...account }: RegisterPatientRequest): Observable<AuthResult> {
    // Le backend ne stocke pas le nom : il est conservé uniquement dans le navigateur.
    return this.http.post<AuthResult>(`${this.apiUrl}/auth/register`, account).pipe(
      tap((result) => this.startSession(result, firstName, lastName))
    );
  }

  getProfile(): Observable<PatientProfile> {
    return this.http.get<PatientProfile>(`${this.apiUrl}/auth/me`).pipe(map((profile) => this.storeProfile(profile)));
  }

  updateProfile(data: UpdateProfileRequest): Observable<PatientProfile> {
    return this.http
      .put<PatientProfile>(`${this.apiUrl}/auth/me`, data)
      .pipe(map((profile) => this.storeProfile(profile)));
  }

  logout(): void {
    localStorage.removeItem(PATIENT_KEY);
    this.patient.set(null);
    this.chatbot.clearConversations();
    this.handleUnauthorized();
  }

  /** Session expirée ou refusée par l'API : retour à la page de connexion. */
  handleUnauthorized(): void {
    localStorage.removeItem(TOKEN_KEY);
    this.token.set(null);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return this.token();
  }

  isLoggedIn(): boolean {
    return this.token() !== null;
  }

  private checkHealth(): Observable<boolean> {
    return this.http.get<{ status: string }>(`${this.apiUrl}/health`).pipe(
      map((response) => response.status === 'ok'),
      catchError(() => of(false)),
      tap((online) => this.backendOnline.set(online))
    );
  }

  private startSession(result: AuthResult, firstName?: string, lastName?: string): void {
    // Un autre patient se connecte sur le même navigateur : ne rien lui montrer du précédent.
    if (this.patient()?.id !== result.patientId) {
      this.patient.set(null);
      this.chatbot.clearConversations();
    }

    localStorage.setItem(TOKEN_KEY, result.token);
    this.token.set(result.token);
    this.backendOnline.set(true);

    this.storeProfile({
      ...this.currentPatient(),
      id: result.patientId,
      telephone: result.telephone,
      typeDiabete: result.typeDiabete,
      role: result.role,
      firstName: firstName || this.currentPatient().firstName,
      lastName: lastName || this.currentPatient().lastName,
    });
    this.refreshProfile();
  }

  private refreshProfile(): void {
    // En cas d'échec, le profil déjà enregistré dans le navigateur reste affiché.
    this.getProfile().subscribe({ error: () => {} });
  }

  private storeProfile(profile: PatientProfile): PatientProfile {
    const { firstName, lastName } = this.currentPatient();
    const stored = { ...profile, firstName: profile.firstName ?? firstName, lastName: profile.lastName ?? lastName };

    this.patient.set(stored);
    localStorage.setItem(PATIENT_KEY, JSON.stringify(stored));
    return stored;
  }

  private readStoredPatient(): PatientProfile | null {
    try {
      return JSON.parse(localStorage.getItem(PATIENT_KEY) ?? 'null');
    } catch {
      return null; // Donnée illisible : on repart sans profil enregistré.
    }
  }
}
