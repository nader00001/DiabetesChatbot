import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NgIf } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { getApiErrorMessage } from '../../utils/api-error';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink, NgIf],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  telephone = '';
  password = '';
  showPassword = false;
  loading = false;
  errorMessage = '';

  constructor(
    private readonly auth: AuthService,
    private readonly router: Router,
    private readonly route: ActivatedRoute
  ) {}

  login(): void {
    this.errorMessage = '';
    if (!this.telephone.trim() || !this.password) {
      this.errorMessage = 'Veuillez saisir votre numéro de téléphone et votre mot de passe.';
      return;
    }

    this.loading = true;
    this.auth.login({ telephone: this.telephone.trim(), password: this.password }).subscribe({
      next: () => {
        this.loading = false;
        const returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/dashboard';
        this.router.navigateByUrl(returnUrl);
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = getApiErrorMessage(err, 'Erreur lors de la connexion. Veuillez réessayer.');
      },
    });
  }
}
