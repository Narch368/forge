# Contributing to Forge

Issues and pull requests are welcome. By contributing, you agree that your contributions are licensed under the [MIT License](./LICENSE).

## Branching

- `main` — always releasable
- `feature/*` — short-lived branches off `main`
- `release/*` — release-prep branches
- No long-lived branches

## Commit conventions

Use [Conventional Commits](https://www.conventionalcommits.org/):

```
feat: add Result.Bind extension
fix: correct off-by-one in PageRequest.Skip
docs: expand exception-handling guide
test: cover ResultExtensions failure path
chore: bump StyleCop.Analyzers
```

## Quality bar (non-negotiable)

Every PR must satisfy these *before* review (also enforced in CI):

- `dotnet build` produces zero warnings (`TreatWarningsAsErrors` is on)
- `dotnet format --verify-no-changes` passes
- Test coverage stays above thresholds: ≥90% on `Forge`, ≥85% on others
- Every public type and member has full XML documentation (CS1591 is an error)
- No `null!` forgiving operator without an inline justification comment
- No `throw new Exception(...)` — use a specific exception type or `Result.Failure(...)`

## Release process

1. Bump `<Version>` in `Directory.Build.props`
2. Update `CHANGELOG.md`
3. Open a PR from `release/x.y.z` → `main`
4. After merge, tag `vX.Y.Z` from `main`
5. CI publishes all four packages to the private feed
