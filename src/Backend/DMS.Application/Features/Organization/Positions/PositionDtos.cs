namespace DMS.Application.Features.Organization.Positions;

public sealed class PositionDto
{
    public Guid Id { get; init; }

    public Guid CompanyId { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public bool IsActive { get; init; }

    public int SortOrder { get; init; }

    public IReadOnlyList<Guid> BranchIds { get; init; } = Array.Empty<Guid>();

    public IReadOnlyList<Guid> DepartmentIds { get; init; } = Array.Empty<Guid>();

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? UpdatedAt { get; init; }
}

public sealed class CreatePositionRequest
{
    public Guid CompanyId { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public bool IsActive { get; init; } = true;

    public IReadOnlyList<Guid> BranchIds { get; init; } = Array.Empty<Guid>();

    public IReadOnlyList<Guid> DepartmentIds { get; init; } = Array.Empty<Guid>();
}

public sealed class UpdatePositionRequest
{
    public Guid CompanyId { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public bool IsActive { get; init; }

    public int SortOrder { get; init; }

    public IReadOnlyList<Guid> BranchIds { get; init; } = Array.Empty<Guid>();

    public IReadOnlyList<Guid> DepartmentIds { get; init; } = Array.Empty<Guid>();
}
