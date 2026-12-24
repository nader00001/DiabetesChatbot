import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgIf, UpperCasePipe } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { getApiErrorMessage } from '../../utils/api-error';
import { PatientProfile } from '../../models/models';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [FormsModule, NgIf, UpperCasePipe],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.css',
})
export class ProfileComponent implements OnInit {
  patient: PatientProfile = this.auth.currentPatient();
  firstName = '';
  lastName = '';
  telephone = '';
  email = '';
  typeDiabete = 'type1';
  sexe = 'Homme';
  age: number | null = null;
  poids: number | null = null;
  taille: number | null = null;
  dateDiagnostic = '';

  saving = false;
  successMessage = '';
  errorMessage = '';

  constructor(readonly auth: AuthService) {}

  ngOnInit(): void {
    // Affiche tout de suite le profil déjà connu, puis celui du serveur dès qu'il arrive.
    this.populateFields(this.auth.currentPatient());
    this.auth.getProfile().subscribe({
      next: (profile) => this.populateFields(profile),
      error: () => {},
    });
  }

  get imc(): number | null {
    if (!this.poids || !this.taille || this.taille <= 0) return null;
    const heightInMeters = this.taille / 100;
    const val = this.poids / (heightInMeters * heightInMeters);
    return Math.round(val * 10) / 10;
  }

  save(): void {
    this.saving = true;
    this.successMessage = '';
    this.errorMessage = '';

    this.auth
      .updateProfile({
        sexe: this.sexe,
        typeDiabete: this.typeDiabete,
        age: this.age ? Number(this.age) : null,
        poids: this.poids ? Number(this.poids) : null,
        taille: this.taille ? Number(this.taille) : null,
        dateDiagnostic: this.dateDiagnostic || null,
      })
      .subscribe({
        next: (updated) => {
          this.saving = false;
          this.populateFields(updated);
          this.successMessage = 'Profil mis à jour avec succès !';
          setTimeout(() => (this.successMessage = ''), 4000);
        },
        error: (err) => {
          this.saving = false;
          this.errorMessage = getApiErrorMessage(err, 'Erreur lors de la sauvegarde du profil.');
        },
      });
  }

  private populateFields(p: PatientProfile): void {
    this.patient = p;
    this.firstName = p.firstName || '';
    this.lastName = p.lastName || '';
    this.telephone = p.telephone || '';
    this.email = p.email || '';
    this.typeDiabete = (p.typeDiabete || 'type1').toLowerCase();
    this.sexe = p.sexe || 'Homme';
    this.age = p.age ?? null;
    this.poids = p.poids ?? null;
    this.taille = p.taille ?? null;
    this.dateDiagnostic = p.dateDiagnostic ? p.dateDiagnostic.slice(0, 10) : '';
  }
}
