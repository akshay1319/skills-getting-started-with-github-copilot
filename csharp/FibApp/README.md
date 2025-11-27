# FibApp

Small .NET console app demonstrating iterative and recursive Fibonacci implementations.

Build & run (requires .NET SDK):

```bash
dotnet build csharp/FibApp
dotnet run --project csharp/FibApp
```

Notes:
- The recursive version is intentionally naive and will be slow for large `n` (exponential time). The program avoids calling the recursive method for `n > 40`.
