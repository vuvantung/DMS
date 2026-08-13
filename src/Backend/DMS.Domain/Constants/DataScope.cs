namespace DMS.Domain.Constants;

/// <summary>
/// Determines WHICH data a permission grant applies to.
/// Separate from Permission (WHAT the user can do).
/// </summary>
public enum DataScope
{
    All = 1,
    Company = 2,
    Branch = 3,
    Department = 4,
    Self = 5,
    Custom = 6
}
