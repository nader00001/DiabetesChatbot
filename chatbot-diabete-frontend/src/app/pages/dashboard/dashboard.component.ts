import { Component, OnInit } from '@angular/core';
import { DatePipe, NgFor, NgIf, UpperCasePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ChatbotService } from '../../services/chatbot.service';
import { TreatmentService } from '../../services/treatment.service';
import { Conversation, Treatment, PatientProfile } from '../../models/models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [NgFor, NgIf, DatePipe, UpperCasePipe, RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
})
export class DashboardComponent implements OnInit {
  today = new Date();
  glucose = [112, 126, 105, 118, 132, 109, 121];
  days = ['Lun', 'Mar', 'Mer', 'Jeu', 'Ven', 'Sam', 'Dim'];

  constructor(
    readonly auth: AuthService,
    readonly chatbot: ChatbotService,
    readonly treatmentService: TreatmentService
  ) {}

  ngOnInit(): void {
    this.chatbot.getHistory().subscribe({ error: () => {} });
  }

  get patient(): PatientProfile {
    return this.auth.currentPatient();
  }

  get treatments(): Treatment[] {
    return this.treatmentService.getTreatments();
  }

  get recent(): Conversation[] {
    return this.chatbot.conversations().slice(0, 3);
  }

  get totalMessages(): number {
    return this.chatbot.conversations().reduce((acc, c) => acc + (c.messages?.length || 0), 0);
  }

  get average(): number {
    return Math.round(this.glucose.reduce((a, b) => a + b, 0) / this.glucose.length);
  }
}
