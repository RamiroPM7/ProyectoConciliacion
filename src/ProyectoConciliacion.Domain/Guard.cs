namespace ProyectoConciliacion.Domain;

/// <summary>Small validation helpers so entities cannot be created in an invalid state.</summary>
internal static class Guard
{
    public static string RequiredText(string value, int maxLength, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);

        var trimmed = value.Trim();

        if (trimmed.Length > maxLength)
        {
            throw new ArgumentException($"Must be {maxLength} characters or fewer.", parameterName);
        }

        return trimmed;
    }
}
