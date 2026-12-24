# GitHub Copilot Instructions

## Project Overview

TaskTracker is a simple console-based task management
application built with C# and .NET 10.

This repository is used to experiment with GitHub Copilot
Coding Agent and GitHub Issues.

## Solution Structure

- TaskTrackerByCopilot: Console application and user interaction.
- TaskTracker.Core: Domain models and business logic.
- TaskTracker.Tests: Unit tests using xUnit.

## Git & Pull Request Workflow

For every task, the agent must:

1. Work on a separate branch created from `master`, using the appropriate prefix: `feat/*`, `fix/*`, `docs/*`, or `refactor/*`.
2. Commit the changes and push the branch to `origin`.
3. Automatically create a pull request targeting `master` through GitHub MCP, with `Closes #<issue_number>` in the description.

## Architecture Rules

1. Keep all business logic inside TaskTracker.Core.
2. Keep console input/output inside TaskTrackerByCopilot.
3. TaskTracker.Core must not depend on TaskTrackerByCopilot.
4. TaskTracker.Tests should reference TaskTracker.Core.
5. Avoid unnecessary abstractions and dependencies.
6. Follow SOLID principles where appropriate.

## Coding Guidelines

- Use clear and descriptive names.
- Prefer simple and readable implementations.
- Write unit tests for new business logic.
- Do not introduce external packages unless necessary.
- Do not modify unrelated functionality.

## Validation

Before completing an issue:

1. Run `dotnet build`.
2. Run `dotnet test`.
3. Ensure all tests pass.