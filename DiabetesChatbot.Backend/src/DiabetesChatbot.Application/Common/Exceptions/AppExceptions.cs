namespace DiabetesChatbot.Application.Common.Exceptions;

/// <summary>La ressource demandée n'existe pas (HTTP 404).</summary>
public class NotFoundException(string resource, object key)
    : Exception($"{resource} '{key}' introuvable.");

/// <summary>La requête contredit l'état actuel, par exemple un téléphone déjà utilisé (HTTP 409).</summary>
public class ConflictException(string message) : Exception(message);
