import { Injectable, signal } from '@angular/core';
import { Treatment } from '../models/models';

const TREATMENTS_KEY = 'diabetecare_treatments';

@Injectable({ providedIn: 'root' })
export class TreatmentService {
  private readonly treatmentsSignal = signal<Treatment[]>(this.getStoredTreatments());

  readonly treatments = this.treatmentsSignal.asReadonly();

  getTreatments(): Treatment[] {
    return this.treatmentsSignal();
  }

  addTreatment(treatment: Omit<Treatment, 'id'>): Treatment {
    const newTreatment: Treatment = {
      ...treatment,
      id: `trt-${Date.now()}`,
    };
    const updated = [newTreatment, ...this.treatmentsSignal()];
    this.treatmentsSignal.set(updated);
    this.saveTreatments(updated);
    return newTreatment;
  }

  removeTreatment(id: string): void {
    const updated = this.treatmentsSignal().filter((t) => t.id !== id);
    this.treatmentsSignal.set(updated);
    this.saveTreatments(updated);
  }

  private getStoredTreatments(): Treatment[] {
    try {
      const data = localStorage.getItem(TREATMENTS_KEY);
      if (!data) return this.getDefaultTreatments();
      return JSON.parse(data);
    } catch {
      return this.getDefaultTreatments();
    }
  }

  private saveTreatments(items: Treatment[]): void {
    try {
      localStorage.setItem(TREATMENTS_KEY, JSON.stringify(items));
    } catch {}
  }

  private getDefaultTreatments(): Treatment[] {
    return [
      {
        id: 'trt-001',
        medicamentNom: 'Lantus (Insuline Glargine)',
        medicamentType: 'insuline',
        dosage: '18',
        uniteDosage: 'UI',
        frequence: '1 fois par jour',
        heuresPrises: ['22:00'],
        dateDebut: '2026-04-20',
        dateFin: null,
        prescripteur: 'Dr. Ben Salah',
        notes: 'Injection sous-cutanée le soir à heure régulière.',
      },
      {
        id: 'trt-002',
        medicamentNom: 'Apidra (Insuline Glulisine)',
        medicamentType: 'insuline',
        dosage: 'Selon protocole repas',
        uniteDosage: 'UI',
        frequence: 'Avant les 3 repas principaux',
        heuresPrises: ['08:00', '13:00', '20:00'],
        dateDebut: '2026-04-20',
        dateFin: null,
        prescripteur: 'Dr. Ben Salah',
        notes: 'Adapter selon le taux de glycémie et l’apport en glucides.',
      },
      {
        id: 'trt-003',
        medicamentNom: 'Metformine 1000mg',
        medicamentType: 'comprime',
        dosage: '1000',
        uniteDosage: 'mg',
        frequence: '2 fois par jour',
        heuresPrises: ['08:00', '20:00'],
        dateDebut: '2025-11-10',
        dateFin: null,
        prescripteur: 'Dr. Ben Salah',
        notes: 'Prendre au milieu des repas pour réduire les troubles digestifs.',
      },
    ];
  }
}
