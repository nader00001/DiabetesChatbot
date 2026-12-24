import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, map, of, tap, throwError } from 'rxjs';
import { environment } from '../../environments/environment';
import { ChatMessage, ChatRequest, ChatResult, Conversation, ConversationDto } from '../models/models';
import { isServerUnavailable } from '../utils/api-error';
import { createOfflineAnswer } from './offline-answers';

const CONVERSATIONS_KEY = 'diabetecare_conversations';
const ACTIVE_SESSION_KEY = 'diabetecare_active_session';
const MAX_TITLE_LENGTH = 40;
const GUID_PATTERN = /^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$/i;

@Injectable({ providedIn: 'root' })
export class ChatbotService {
  private readonly apiUrl = environment.apiUrl;

  readonly activeSessionId = signal<string | null>(localStorage.getItem(ACTIVE_SESSION_KEY));
  readonly conversations = signal<Conversation[]>(this.readStoredConversations());

  constructor(private readonly http: HttpClient) {}

  sendMessage(question: string, sessionId: string | null): Observable<ChatResult> {
    // Une conversation commencée hors ligne a un identifiant local, inconnu du backend.
    const isServerSession = sessionId !== null && GUID_PATTERN.test(sessionId);
    const request: ChatRequest = { question, sessionId: isServerSession ? sessionId : null };

    return this.http.post<ChatResult>(`${this.apiUrl}/chat`, request).pipe(
      catchError((error: HttpErrorResponse) =>
        isServerUnavailable(error) ? of(createOfflineAnswer(question, sessionId)) : throwError(() => error)
      ),
      tap((result) => {
        this.setSessionId(result.sessionId);
        this.addExchange(question, result);
      })
    );
  }

  getHistory(): Observable<Conversation[]> {
    return this.http.get<ConversationDto[]>(`${this.apiUrl}/chat/history`).pipe(
      map((history) => {
        const merged = this.mergeWithLocal(history.map(toConversation));
        this.saveConversations(merged);
        return merged;
      })
    );
  }

  startNewSession(): void {
    this.activeSessionId.set(null);
    localStorage.removeItem(ACTIVE_SESSION_KEY);
  }

  setSessionId(sessionId: string): void {
    this.activeSessionId.set(sessionId);
    localStorage.setItem(ACTIVE_SESSION_KEY, sessionId);
  }

  /** Efface du navigateur les conversations du patient (déconnexion ou changement de compte). */
  clearConversations(): void {
    this.startNewSession();
    this.conversations.set([]);
    localStorage.removeItem(CONVERSATIONS_KEY);
  }

  private addExchange(question: string, result: ChatResult): void {
    const newMessages = [createUserMessage(question), createBotMessage(result)];
    const conversations = this.conversations();

    if (conversations.some((c) => c.id === result.sessionId)) {
      this.saveConversations(
        conversations.map((c) =>
          c.id === result.sessionId ? { ...c, messages: [...c.messages, ...newMessages] } : c
        )
      );
      return;
    }

    this.saveConversations([
      { id: result.sessionId, title: createTitle(question), createdAt: new Date(), messages: newMessages },
      ...conversations,
    ]);
  }

  /** La version du serveur est prioritaire ; les conversations hors ligne sont conservées. */
  private mergeWithLocal(serverConversations: Conversation[]): Conversation[] {
    const byId = new Map([...this.conversations(), ...serverConversations].map((c) => [c.id, c]));
    return [...byId.values()].sort((a, b) => b.createdAt.getTime() - a.createdAt.getTime());
  }

  private saveConversations(conversations: Conversation[]): void {
    this.conversations.set(conversations);
    localStorage.setItem(CONVERSATIONS_KEY, JSON.stringify(conversations));
  }

  private readStoredConversations(): Conversation[] {
    try {
      const stored: Conversation[] = JSON.parse(localStorage.getItem(CONVERSATIONS_KEY) ?? '[]');
      // JSON ne connaît pas le type Date : les dates sont relues comme du texte.
      return stored.map((c) => ({
        ...c,
        createdAt: new Date(c.createdAt),
        messages: c.messages.map((m) => ({ ...m, createdAt: new Date(m.createdAt) })),
      }));
    } catch {
      return []; // Donnée illisible : l'historique sera rechargé depuis le serveur.
    }
  }
}

export function createUserMessage(content: string): ChatMessage {
  return { id: `u-${Date.now()}`, role: 'USER', content, createdAt: new Date() };
}

export function createBotMessage(result: ChatResult): ChatMessage {
  return {
    id: `b-${Date.now()}`,
    role: 'BOT',
    content: result.reponse,
    createdAt: new Date(result.timestamp),
    intention: result.intention,
    categories: result.categories,
    emergency: result.emergency,
    sources: result.sources,
    confidence: result.confiance,
  };
}

function toConversation(dto: ConversationDto): Conversation {
  const messages = dto.messages.map((m) => ({ ...m, createdAt: new Date(m.createdAt) }));
  const firstQuestion = messages.find((m) => m.role === 'USER')?.content ?? 'Conversation';
  return { id: dto.id, title: createTitle(firstQuestion), createdAt: new Date(dto.createdAt), messages };
}

function createTitle(question: string): string {
  return question.length > MAX_TITLE_LENGTH ? `${question.slice(0, MAX_TITLE_LENGTH)}…` : question;
}
