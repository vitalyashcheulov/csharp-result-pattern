using ResultPattern;

namespace ResultPattern.Tests;

public class ResultTests
{
    [Fact]
    public void Success_carries_value()
    {
        var result = Result<int>.Success(42);

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(42, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_carries_error()
    {
        var result = Result<int>.Failure("boom");

        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal("boom", result.Error);
    }

    [Fact]
    public void Map_transforms_value_on_success()
    {
        var result = Result<int>.Success(10).Map(x => x * 2);

        Assert.True(result.IsSuccess);
        Assert.Equal(20, result.Value);
    }

    [Fact]
    public void Map_passes_error_through_on_failure()
    {
        var result = Result<int>.Failure("bad").Map(x => x * 2);

        Assert.True(result.IsFailure);
        Assert.Equal("bad", result.Error);
    }

    [Fact]
    public void Bind_chains_on_success()
    {
        var result = Result<int>.Success(4).Bind(x => Result<int>.Success(x + 1));

        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value);
    }

    [Fact]
    public void Bind_short_circuits_on_failure()
    {
        var called = false;
        var result = Result<int>.Failure("stop").Bind(x =>
        {
            called = true;
            return Result<int>.Success(x);
        });

        Assert.True(result.IsFailure);
        Assert.False(called);
    }

    [Fact]
    public void Match_selects_success_branch()
    {
        var text = Result<int>.Success(7).Match(v => $"ok {v}", e => $"err {e}");
        Assert.Equal("ok 7", text);
    }

    [Fact]
    public void Match_selects_failure_branch()
    {
        var text = Result<int>.Failure("nope").Match(v => $"ok {v}", e => $"err {e}");
        Assert.Equal("err nope", text);
    }
}
