import { Component, OnInit } from '@angular/core';
import { DatePipe, NgFor, NgIf } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Conversation } from '../../models/models';
import { ChatbotService } from '../../services/chatbot.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-history',
  standalone: true,
  imports: [NgFor, NgIf, DatePipe, RouterLink, FormsModule],
  templateUrl: './history.component.html',
  styleUrl: './history.component.css',
})
export class HistoryComponent implements OnInit {
  conversations: Conversation[] = [];
  selected: Conversation | null = null;
  searchQuery = '';
  loading = false;
  patientInitial = 'P';

  constructor(
    private readonly chatbot: ChatbotService,
    readonly auth: AuthService
  ) {}

  ngOnInit(): void {
    const p = this.auth.currentPatient();
    this.patientInitial = p.firstName ? p.firstName.charAt(0).toUpperCase() : 'P';
    this.loadHistory();
  }

  loadHistory(): void {
    this.loading = true;
    this.chatbot.getHistory().subscribe({
      next: (list) => {
        this.conversations = list;
        this.selected = this.conversations[0] ?? null;
        this.loading = false;
      },
      error: () => {
        this.conversations = this.chatbot.conversations();
        this.selected = this.conversations[0] ?? null;
        this.loading = false;
      },
    });
  }

  get filteredConversations(): Conversation[] {
    if (!this.searchQuery.trim()) return this.conversations;
    const q = this.searchQuery.toLowerCase();
    return this.conversations.filter(
      (c) =>
        (c.title || '').toLowerCase().includes(q) ||
        c.messages.some((m) => m.content.toLowerCase().includes(q))
    );
  }

  select(item: Conversation): void {
    this.selected = item;
  }
}
