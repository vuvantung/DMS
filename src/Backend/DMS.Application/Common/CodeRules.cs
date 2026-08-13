using System.Text.RegularExpressions;

namespace DMS.Application.Common;

public static class CodeRules
{
    public static readonly Regex Pattern = new(
        @"^[A-Za-z0-9][A-Za-z0-9._-]{0,49}$",
        RegexOptions.Compiled);

    public const string Message =
        "Code must start with a letter or digit and contain only letters, digits, dots, underscores, or hyphens (max 50).";
}
