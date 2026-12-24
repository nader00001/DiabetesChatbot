import { Component, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NgIf, UpperCasePipe } from '@angular/common';
import { AuthService } from '../services/auth.service';
import { PatientProfile } from '../models/models';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, NgIf, UpperCasePipe],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.css',
})
export class MainLayoutComponent {
  menuOpen = signal(false);

  constructor(readonly auth: AuthService) {}

  get patient(): PatientProfile {
    return this.auth.currentPatient();
  }

  get initial(): string {
    const fn = this.patient.firstName || 'P';
    return fn.charAt(0).toUpperCase();
  }

  closeMenu(): void {
    this.menuOpen.set(false);
  }

  logout(): void {
    this.auth.logout();
  }
}
