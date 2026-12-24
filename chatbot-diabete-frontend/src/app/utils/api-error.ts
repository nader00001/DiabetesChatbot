import { HttpErrorResponse } from '@angular/common/http';

/** Vrai si l'API est injoignable ou en panne (et non si elle a refusé la requête). */
export function isServerUnavailable(error: HttpErrorResponse): boolean {
  return error.status === 0 || error.status >= 500;
}

/** Extrait un message lisible d'une erreur de l'API (format ProblemDetails). */
export function getApiErrorMessage(error: HttpErrorResponse, defaultMessage: string): string {
  if (error.status === 0) {
    return 'Impossible de joindre le serveur. Vérifiez que le backend est démarré.';
  }

  const fieldErrors = Object.values<string[]>(error.error?.errors ?? {}).flat();
  return fieldErrors[0] ?? error.error?.detail ?? defaultMessage;
}
