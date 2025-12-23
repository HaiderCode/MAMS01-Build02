# Contributing Guidelines

## Overview
This repository targets .NET 10 and C# 14. Follow the rules below to keep code consistent and maintainable across Mams.Core, Mams.Data, Mams.Service, and Mams.UI.

## Coding Style
- Use file-scoped namespaces.
- Indent with 4 spaces, LF line endings, UTF-8 encoding.
- Enable nullable reference types and use nullability annotations to express intent.
- Prefer `var` for built-in types and when the type is apparent; otherwise use explicit types.
- Favor expression-bodied members for simple one-liners when readable.
- Use `target-typed new` where it improves readability.
- Prefer `using` declarations (not blocks) for disposable resources where appropriate.
- Write XML `<summary>` documentation for all public types and public members. Internal/private members may use standard comments.

## Naming Conventions
- Interfaces start with `I` (e.g., `IRepository`).
- Private readonly fields use `_camelCase`.
- Types and public members use `PascalCase`.

## Blazor specifics
- Prefer cascading authentication state or `AuthenticationStateProvider` for authentication UI.
- Keep CSS in component-scoped files using Blazor CSS isolation; use `::deep` when necessary and intentionally.

## EF Core & Data Access
- Use `AsNoTracking()` for read-only queries to reduce tracking overhead.
- Explicitly materialize projection results with `.ToList()` or similar before returning DTOs.
- Configure relationships and keys explicitly in `OnModelCreating`.
- Prefer explicit DTO projection queries to limit data pulled from the database.

## Authentication & Security
- Register antiforgery services (`builder.Services.AddAntiforgery(...)`) and validate tokens in controllers or with filters. There is no `app.UseAntiforgery()` middleware.
- Configure cookie `SecurePolicy` based on environment to avoid blocking local development.

## Commit messages & PRs
- Use conventional commit-style summaries: `feat:`, `fix:`, `chore:`, `refactor:`, `docs:`.
- Open a PR for non-trivial changes. Include a short description, changed files, and reasoning.

## Validation & Tests
- Run `dotnet build` and `dotnet test` for all projects.
- Run `dotnet ef migrations list` and validate DbContext model snapshot if making schema changes.
- Use static analyzers (recommended: Roslyn analyzers, StyleCop) configured via `EditorConfig`.

## How to run locally
1. Ensure .NET 10 SDK is installed.
2. Update `appsettings.Development.json` with an appropriate SQL Server connection.
3. Run `dotnet ef database update` in `Mams.Data` or let `DatabaseInitializerService` seed the DB.
4. Launch `Mams.UI` from Visual Studio or `dotnet run` in the project folder.

## Review checklist
- [ ] Build succeeds for all projects.
- [ ] No unexpected warnings from analyzers.
- [ ] All public APIs have `<summary>` documentation.
- [ ] Authentication and authorization policies are enforced.
- [ ] Database migrations align with model snapshot.