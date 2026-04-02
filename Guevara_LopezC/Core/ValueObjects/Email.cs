
using Guevara_LopezC.Core.Exeptions;

namespace Guevara_LopezC.Core.ValueObjects;

public record Email
{
    public string Value { get; } = null!;
    public Email(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new BusinessRuleException($"El {nameof(email)} es requerido");
        }
        if (!email.Contains("@"))
        {
            throw new BusinessRuleException($"El {nameof(email)} no es válido");
        }
        Value = email;
    }
}

