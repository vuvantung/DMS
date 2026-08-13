using DMS.Shared.Results;

namespace DMS.UnitTests;

public class ResultTests
{
    [Fact]
    public void Success_Should_Set_IsSuccess_True()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Null(result.Error);
        Assert.Equal(ErrorType.None, result.ErrorType);
    }

    [Fact]
    public void Failure_Should_Set_Error_Message()
    {
        var result = Result.Failure("Something went wrong");

        Assert.True(result.IsFailure);
        Assert.Equal("Something went wrong", result.Error);
        Assert.Equal(ErrorType.Validation, result.ErrorType);
    }

    [Fact]
    public void Success_With_Value_Should_Expose_Value()
    {
        var result = Result.Success(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Conflict_Should_Set_Conflict_ErrorType()
    {
        var result = Result.Conflict("Duplicate");

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }
}
