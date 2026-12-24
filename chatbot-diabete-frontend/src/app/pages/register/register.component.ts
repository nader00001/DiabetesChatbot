import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { NgIf } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { getApiErrorMessage } from '../../utils/api-error';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink, NgIf],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
  firstName = '';
  lastName = '';
  telephone = '';
  password = '';
  sexe = 'Homme';
  typeDiabete = 'type1';
  age: number | null = null;
  poids: number | null = null;
  taille: number | null = null;
  dateDiagnostic = '';
  consent = true;

  loading = false;
  errorMessage = '';

  constructor(
    private readonly auth: AuthService,
    private readonly router: Router
  ) {}

  register(): void {
    this.errorMessage = '';

    if (!this.telephone.trim()) {
      this.errorMessage = 'Veuillez saisir votre numéro de téléphone.';
      return;
    }

    if (!this.password || this.password.length < 8) {
      this.errorMessage = 'Le mot de passe doit comporter au moins 8 caractères.';
      return;
    }

    if (!this.consent) {
      this.errorMessage = 'Veuillez accepter les conditions d’utilisation.';
      return;
    }

    this.loading = true;
    this.auth
      .register({
        telephone: this.telephone.trim(),
        password: this.password,
        sexe: this.sexe,
        typeDiabete: this.typeDiabete,
        age: this.age,
        dateDiagnostic: this.dateDiagnostic || null,
        poids: this.poids,
        taille: this.taille,
        firstName: this.firstName.trim() || 'Patient',
        lastName: this.lastName.trim() || '',
      })
      .subscribe({
        next: () => {
          this.loading = false;
          this.router.navigateByUrl('/dashboard');
        },
        error: (err) => {
          this.loading = false;
          this.errorMessage = getApiErrorMessage(err, 'Erreur lors de la création du compte. Vérifiez les informations saisies.');
        },
      });
  }
}
