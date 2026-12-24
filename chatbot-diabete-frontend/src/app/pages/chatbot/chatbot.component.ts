import { Component, OnInit, ElementRef, ViewChild, AfterViewChecked } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { DatePipe, NgFor, NgIf } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { ChatMessage } from '../../models/models';
import { ChatbotService, createBotMessage, createUserMessage } from '../../services/chatbot.service';
import { AuthService } from '../../services/auth.service';
import { getApiErrorMessage } from '../../utils/api-error';

@Component({
  selector: 'app-chatbot',
  standalone: true,
  imports: [FormsModule, NgFor, NgIf, DatePipe],
  templateUrl: './chatbot.component.html',
  styleUrl: './chatbot.component.css',
})
export class ChatbotComponent implements OnInit, AfterViewChecked {
  @ViewChild('messagesContainer') private messagesContainer?: ElementRef<HTMLElement>;

  question = '';
  sending = false;
  selectedMode: 'tunisien' | 'francais' = 'tunisien';
  activeSessionId: string | null = null;
  patientInitial = 'P';

  messages: ChatMessage[] = [];

  tunisianSuggestions = [
    'شنيا علامات هبوط السكر؟',
    'شنوّة نجم ناكل في العشاء؟',
    'عندي سؤال على جرعة الإنسولين',
    'كيفاش نتصرف في الرياضة مع السكر؟',
  ];

  frenchSuggestions = [
    'Quels sont les signes d’hypoglycémie ?',
    'Que puis-je manger pour un repas équilibré ?',
    'Comment gérer mes doses d’insuline ?',
    'Que faire en cas d’hyperglycémie au réveil ?',
  ];

  constructor(
    readonly chatbot: ChatbotService,
    readonly auth: AuthService,
    private readonly route: ActivatedRoute
  ) {}

  get suggestions(): string[] {
    return this.selectedMode === 'tunisien' ? this.tunisianSuggestions : this.frenchSuggestions;
  }

  ngOnInit(): void {
    const p = this.auth.currentPatient();
    this.patientInitial = p.firstName ? p.firstName.charAt(0).toUpperCase() : 'P';

    this.route.queryParams.subscribe((params) => {
      const sessionId = params['session'];
      if (sessionId) {
        this.loadSession(sessionId);
      } else {
        this.initDefaultSession();
      }
    });
  }

  ngAfterViewChecked(): void {
    this.scrollToBottom();
  }

  selectMode(mode: 'tunisien' | 'francais'): void {
    this.selectedMode = mode;
  }

  initDefaultSession(): void {
    this.activeSessionId = this.chatbot.activeSessionId();
    if (this.activeSessionId) {
      const conv = this.chatbot.conversations().find((c) => c.id === this.activeSessionId);
      if (conv && conv.messages.length > 0) {
        this.messages = [...conv.messages];
        return;
      }
    }

    this.messages = [
      this.createInfoMessage(
        this.selectedMode === 'tunisien'
          ? 'عسلامتك 👋\nأنا المساعد الطبي الذكي متاع DiabèteCare. تنجم تسألني على السكري، العلاج، الأكل أو النشاط البدني. أنا متصل مباشرة بقاعدة المعرفة الطبية والـ Backend .'
          : 'Bonjour 👋\nJe suis l’assistant médical intelligent de DiabèteCare. Vous pouvez me poser toutes vos questions sur le diabète, votre traitement, votre alimentation ou vos activités physiques.'
      ),
    ];
  }

  loadSession(sessionId: string): void {
    this.activeSessionId = sessionId;
    this.chatbot.setSessionId(sessionId);
    const conv = this.chatbot.conversations().find((c) => c.id === sessionId);
    if (conv) {
      this.messages = [...conv.messages];
    } else {
      this.initDefaultSession();
    }
  }

  startNewSession(): void {
    this.chatbot.startNewSession();
    this.activeSessionId = null;
    this.messages = [
      this.createInfoMessage(
        this.selectedMode === 'tunisien'
          ? 'مرحبا بك في محادثة جديدة 👋 كيفاش نجم نعاونك اليوم؟'
          : 'Nouvelle conversation initialisée 👋 En quoi puis-je vous aider aujourd’hui ?'
      ),
    ];
  }

  useSuggestion(text: string): void {
    this.question = text;
    this.send();
  }

  send(): void {
    const value = this.question.trim();
    if (!value || this.sending) return;

    this.messages.push(createUserMessage(value));
    this.question = '';
    this.sending = true;

    this.chatbot.sendMessage(value, this.activeSessionId).subscribe({
      next: (result) => {
        this.activeSessionId = result.sessionId;
        this.messages.push(createBotMessage(result));
        this.sending = false;
      },
      error: (error: HttpErrorResponse) => {
        const message = getApiErrorMessage(error, 'Votre message n’a pas pu être envoyé. Veuillez réessayer.');
        this.messages.push(this.createInfoMessage(message));
        this.sending = false;
      },
    });
  }

  private createInfoMessage(content: string): ChatMessage {
    return { id: `info-${Date.now()}`, role: 'BOT', content, createdAt: new Date(), sources: ['DiabèteCare AI'] };
  }

  private scrollToBottom(): void {
    const container = this.messagesContainer?.nativeElement;
    if (container) {
      container.scrollTop = container.scrollHeight;
    }
  }
}
