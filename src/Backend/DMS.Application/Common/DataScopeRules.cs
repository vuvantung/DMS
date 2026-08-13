using DMS.Domain.Constants;

namespace DMS.Application.Common;

/// <summary>
/// Helpers for comparing <see cref="DataScope"/> values.
/// Wider scopes grant access to more data: All &gt; Company &gt; Branch &gt; Department &gt; Self &gt; Custom.
/// </summary>
public static class DataScopeRules
{
    /// <summary>
    /// Returns true when <paramref name="a"/> is wider than <paramref name="b"/>.
    /// Lower enum ordinal means wider scope.
    /// </summary>
    public static bool IsWider(DataScope a, DataScope b) => (int)a < (int)b;
}
