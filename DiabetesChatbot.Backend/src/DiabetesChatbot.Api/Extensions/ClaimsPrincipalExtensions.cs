using System.Security.Claims;

namespace DiabetesChatbot.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Identifiant du patient connecté, lu dans son jeton JWT.</summary>
    public static Guid GetPatientId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id)
            ? id
            : throw new UnauthorizedAccessException("Jeton invalide.");
    }
}
