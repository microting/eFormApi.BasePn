#nullable enable
using System;
using System.Linq;

namespace Microting.eFormApi.BasePn.Infrastructure.Helpers;

/// <summary>
/// Helpers for phone-only logins: E.164 normalisation and the synthetic address stored in the
/// e-mail column for users that have no real e-mail.
/// </summary>
public static class PhoneOnlyLogin
{
    private const string DomainName = "phone.invalid";

    public static string Domain => DomainName;

    /// <summary>
    /// E.164 as my.microting.com stores it; 8 digits alone, not starting with 0, are a Danish number (+45). Spaces and dashes
    /// are dropped, a leading 00 is +. Null when it is not a number.
    /// </summary>
    public static string? ToE164(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return null;
        }

        var compact = new string(phone.Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray());
        if (compact.StartsWith("00", StringComparison.Ordinal))
        {
            compact = "+" + compact[2..];
        }
        else if (compact.Length == 8 && compact[0] != '0' && compact.All(char.IsAsciiDigit))
        {
            compact = "+45" + compact;
        }

        return compact.Length is >= 8 and <= 16 && compact[0] == '+' && compact[1] != '0' &&
               compact.Skip(1).All(char.IsAsciiDigit)
            ? compact
            : null;
    }

    /// <summary>"+4520000001" becomes "4520000001@phone.invalid".</summary>
    public static string SyntheticEmail(string e164) => $"{e164.TrimStart('+')}@{DomainName}";

    public static bool IsSynthetic(string? email)
        => email != null && email.EndsWith("@" + DomainName, StringComparison.OrdinalIgnoreCase);
}
