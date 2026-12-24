import { Routes } from '@angular/router';
import { LoginComponent } from './pages/login/login.component';
import { RegisterComponent } from './pages/register/register.component';
import { MainLayoutComponent } from './layout/main-layout.component';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { ChatbotComponent } from './pages/chatbot/chatbot.component';
import { HistoryComponent } from './pages/history/history.component';
import { TreatmentsComponent } from './pages/treatments/treatments.component';
import { ProfileComponent } from './pages/profile/profile.component';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: 'login', component: LoginComponent, title: 'Connexion | DiabèteCare' },
  { path: 'register', component: RegisterComponent, title: 'Inscription | DiabèteCare' },
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: 'dashboard', component: DashboardComponent, title: 'Tableau de bord | DiabèteCare' },
      { path: 'chatbot', component: ChatbotComponent, title: 'Assistant IA | DiabèteCare' },
      { path: 'history', component: HistoryComponent, title: 'Historique | DiabèteCare' },
      { path: 'treatments', component: TreatmentsComponent, title: 'Traitements | DiabèteCare' },
      { path: 'profile', component: ProfileComponent, title: 'Mon profil | DiabèteCare' },
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
    ],
  },
  { path: '**', redirectTo: 'dashboard' },
];
