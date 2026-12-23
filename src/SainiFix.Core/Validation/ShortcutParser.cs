using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using SainiFix.Core.Models;

namespace SainiFix.Core.Validation;

/// <summary>Parses and validates shortcut text such as "Alt+X". Never records typed text; it only validates one combination.</summary>
public static partial class ShortcutParser
{
    public static bool TryParse(string? text, [NotNullWhen(true)] out ParsedShortcut? shortcut, out string error)
    {
        shortcut = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            error = "Enter a shortcut such as Alt+X.";
            return false;
        }

        bool ctrl = false, alt = false, shift = false;
        string? key = null;

        foreach (var rawToken in text.Split('+'))
        {
            var token = rawToken.Trim();
            if (token.Length == 0)
            {
                error = "The shortcut has an empty part. Use the form Alt+X.";
                return false;
            }

            switch (token.ToLowerInvariant())
            {
                case "ctrl" or "control":
                    ctrl = true;
                    break;
                case "alt" or "option":
                    alt = true;
                    break;
                case "shift":
                    shift = true;
                    break;
                case "win" or "windows" or "meta" or "cmd" or "command":
                    error = "The Windows or Command key can't be used. Use Ctrl or Alt instead.";
                    return false;
                default:
                    if (key is not null)
                    {
                        error = "Use exactly one key together with the modifiers, for example Alt+X.";
                        return false;
                    }

                    var normalized = NormalizeKey(token);
                    if (normalized is null)
                    {
                        error = $"'{token}' can't be used. Use a letter, a number, F1–F12 or Space.";
                        return false;
                    }

                    key = normalized;
                    break;
            }
        }

        if (key is null)
        {
            error = "Add a key after the modifiers, for example Alt+X.";
            return false;
        }

        if (!ctrl && !alt)
        {
            error = "Include Ctrl or Alt so the shortcut doesn't block normal typing.";
            return false;
        }

        shortcut = new ParsedShortcut(ctrl, alt, shift, key);
        error = string.Empty;
        return true;
    }

    private static string? NormalizeKey(string token)
    {
        if (token.Length == 1 && char.IsAsciiLetter(token[0]))
        {
            return token.ToUpperInvariant();
        }

        if (token.Length == 1 && char.IsAsciiDigit(token[0]))
        {
            return token;
        }

        if (string.Equals(token, "space", StringComparison.OrdinalIgnoreCase))
        {
            return "Space";
        }

        return FunctionKey().IsMatch(token) ? token.ToUpperInvariant() : null;
    }

    [GeneratedRegex("^[fF]([1-9]|1[0-2])$")]
    private static partial Regex FunctionKey();
}
