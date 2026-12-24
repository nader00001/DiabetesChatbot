import { Component } from '@angular/core';
import { NgFor, NgIf, TitleCasePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TreatmentService } from '../../services/treatment.service';
import { Treatment } from '../../models/models';

@Component({
  selector: 'app-treatments',
  standalone: true,
  imports: [NgFor, NgIf, TitleCasePipe, FormsModule],
  templateUrl: './treatments.component.html',
  styleUrl: './treatments.component.css',
})
export class TreatmentsComponent {
  showModal = false;

  newNom = '';
  newType: 'insuline' | 'comprime' | 'injectable' = 'insuline';
  newDosage = '';
  newUnite = 'UI';
  newFrequence = '1 fois par jour';
  newHeures = '08:00';
  newPrescripteur = 'Dr. Médecin traitant';
  newNotes = '';

  constructor(readonly treatmentService: TreatmentService) {}

  get treatments(): Treatment[] {
    return this.treatmentService.getTreatments();
  }

  openAddModal(): void {
    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
  }

  saveTreatment(): void {
    if (!this.newNom.trim()) return;

    const heuresArray = this.newHeures
      ? this.newHeures.split(',').map((h) => h.trim()).filter((h) => !!h)
      : [];

    this.treatmentService.addTreatment({
      medicamentNom: this.newNom.trim(),
      medicamentType: this.newType,
      dosage: this.newDosage.trim() || '1',
      uniteDosage: this.newUnite.trim() || 'UI',
      frequence: this.newFrequence.trim() || 'Quotidien',
      heuresPrises: heuresArray,
      dateDebut: new Date().toISOString().slice(0, 10),
      dateFin: null,
      prescripteur: this.newPrescripteur.trim() || 'Médecin traitant',
      notes: this.newNotes.trim(),
    });

    this.resetForm();
    this.closeModal();
  }

  remove(id: string): void {
    if (confirm('Voulez-vous vraiment retirer ce traitement de votre dossier ?')) {
      this.treatmentService.removeTreatment(id);
    }
  }

  private resetForm(): void {
    this.newNom = '';
    this.newType = 'insuline';
    this.newDosage = '';
    this.newUnite = 'UI';
    this.newFrequence = '1 fois par jour';
    this.newHeures = '08:00';
    this.newPrescripteur = 'Dr. Médecin traitant';
    this.newNotes = '';
  }
}
