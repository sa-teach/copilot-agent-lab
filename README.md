# Copilot Agent Lab

## English

### Project Overview

This repository is a practical lab for learning how AI agents interact with GitHub through the Model Context Protocol (MCP). It uses GitHub Copilot Agent Mode in Visual Studio 2026 while working through the Microsoft Learn module [Tooling, MCP, and Agent Execution Environments](https://microsoft.com).

### Workflow & Execution Boundaries

1. A task is described in a GitHub Issue using the 4D approach: Delegation, Description, Discernment, and Diligence.
2. The agent reads the issue through GitHub MCP.
3. Changes are developed on a separate branch; the agent follows the repository's `.github/copilot-instructions.md` and stays within the issue's scope.
4. Changes are validated locally with `dotnet build` and `dotnet test`.
5. The agent opens a pull request through MCP and includes `Closes #N` in its description.
6. A human reviews the changes and controls the final `Squash and merge`.

### Lessons Learned

- Visual Studio 2026 Agent Mode together with GitHub MCP provides a local alternative to the cloud-based Copilot Coding Agent workflow for Copilot Free users.
- `.github/copilot-instructions.md` and well-scoped 4D issues help prevent unrelated changes; reviewing `git diff` is an important self-check.
- Keep local MCP configuration isolated by ignoring `.mcp.json`, and retain human control over branch merging.

### Solution Structure (.NET 10)

- `TaskTracker.Core` — domain models (`TaskItem`, `TaskSortField`) and `TaskService` for case-insensitive search, state filtering, and date sorting.
- `TaskTrackerByCopilot` — console demonstration application.
- `TaskTracker.Tests` — xUnit unit tests.

### Build and Run

From the repository root:

```sh
dotnet build
dotnet test
dotnet run --project TaskTrackerByCopilot
```

## Русский

### О проекте

Этот репозиторий — практический стенд для изучения взаимодействия ИИ-агентов с GitHub через Model Context Protocol (MCP). В нём используется GitHub Copilot Agent Mode в Visual Studio 2026 в рамках прохождения модуля Microsoft Learn [Tooling, MCP, and Agent Execution Environments](https://microsoft.com).

### Рабочий процесс и границы выполнения

1. Задача описывается в GitHub Issue с использованием подхода 4D: Delegation, Description, Discernment и Diligence.
2. Агент читает Issue через GitHub MCP.
3. Изменения разрабатываются в отдельной ветке; агент следует правилам `.github/copilot-instructions.md` и не выходит за рамки задачи.
4. Изменения проверяются локально командами `dotnet build` и `dotnet test`.
5. Агент создаёт Pull Request через MCP и добавляет в описание `Closes #N`.
6. Человек проверяет изменения и контролирует итоговое слияние `Squash and merge`.

### Практические выводы

- Связка Visual Studio 2026 Agent Mode и GitHub MCP — локальная альтернатива облачному процессу Copilot Coding Agent для пользователей Copilot Free.
- `.github/copilot-instructions.md` и чётко сформулированные задачи в формате 4D помогают избегать посторонних изменений; самопроверка через `git diff` важна.
- Локальную конфигурацию MCP следует изолировать, добавив `.mcp.json` в `.gitignore`, а слияние веток оставлять под контролем человека.

### Структура решения (.NET 10)

- `TaskTracker.Core` — доменные модели (`TaskItem`, `TaskSortField`) и `TaskService` для поиска без учёта регистра, фильтрации по статусу и сортировки по датам.
- `TaskTrackerByCopilot` — консольное демонстрационное приложение.
- `TaskTracker.Tests` — модульные тесты на xUnit.

### Сборка и запуск

Из корневой папки репозитория выполните:

```sh
dotnet build
dotnet test
dotnet run --project TaskTrackerByCopilot
```
