# csharp-result-pattern

A tiny, dependency-free **`Result` / `Result<T>`** type for explicit, exception-free error handling in C#.

Instead of throwing for expected failures, return a value that says *succeeded with this* or *failed because of that* — and compose operations with `Map`, `Bind`, and `Match` (railway-oriented programming).

## Why

Exceptions are great for the truly exceptional, but noisy for ordinary "this might not work" flows (validation, lookups, parsing). A `Result` makes the failure path explicit in the type system and keeps call sites readable.

## Usage

```csharp
using ResultPattern;

Result<int> Parse(string s) =>
    int.TryParse(s, out var n)
        ? Result<int>.Success(n)
        : Result<int>.Failure($"'{s}' is not a number");

Result<int> Half(int n) =>
    n % 2 == 0
        ? Result<int>.Success(n / 2)
        : Result<int>.Failure("odd number");

string message = Parse("42")
    .Bind(Half)                 // chain a result-returning step
    .Map(x => x + 1)            // transform the value
    .Match(
        onSuccess: v => $"ok: {v}",
        onFailure: e => $"error: {e}");

// message == "ok: 22"
```

## API

| Member | Description |
| ------ | ----------- |
| `Result.Success()` / `Result.Failure(error)` | Non-generic success/failure |
| `Result<T>.Success(value)` / `Result<T>.Failure(error)` | Carries a value on success |
| `Map(Func<T,TOut>)` | Transform the value, pass errors through |
| `Bind(Func<T,Result<TOut>>)` | Chain another result-returning operation |
| `Match(onSuccess, onFailure)` | Collapse both branches into one value |

Both types are `readonly struct`s — no heap allocation for the wrapper.

## License

MIT
