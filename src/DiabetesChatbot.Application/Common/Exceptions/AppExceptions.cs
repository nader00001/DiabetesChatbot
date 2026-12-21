namespace DiabetesChatbot.Application.Common.Exceptions;

/// <summary>The requested resource does not exist (mapped to HTTP 404).</summary>
public sealed class NotFoundException(string resource, object key)
    : Exception($"{resource} '{key}' was not found.");

/// <summary>The request conflicts with the current state, e.g. a duplicate phone number (mapped to HTTP 409).</summary>
public sealed class ConflictException(string message) : Exception(message);
