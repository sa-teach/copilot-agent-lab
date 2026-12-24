# Copilot Agent Lab

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/) [![C#](https://img.shields.io/badge/C%23-68217A?style=flat-square&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/) [![xUnit](https://img.shields.io/badge/xUnit-5C2D91?style=flat-square&logo=xunit&logoColor=white)](https://xunit.net/) [![MCP](https://img.shields.io/badge/Model%20Context%20Protocol-MCP-0A7EA4?style=flat-square)](https://modelcontextprotocol.io/) [![Visual Studio 2026](https://img.shields.io/badge/Visual%20Studio-2026-5C2D91?style=flat-square&logo=visualstudio&logoColor=white)](https://visualstudio.microsoft.com/)

[English](#english) • [Русский](#русский)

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

```mermaid
flowchart LR
    I["GitHub Issue (4D)"] --> M["GitHub MCP"] --> A["VS 2026 Agent (Branch)"] --> T["dotnet build & test"] --> P["Pull Request"] --> H["Human Review & Squash Merge"]
```

### Lessons Learned

- **Local agent workflow:** Visual Studio 2026 Agent Mode together with GitHub MCP provides a local alternative to the cloud-based Copilot Coding Agent workflow for Copilot Free users.
- **Scoped changes:** `.github/copilot-instructions.md` and well-scoped 4D issues help prevent unrelated changes; reviewing `git diff` is an important self-check.
- **Safe collaboration:** Keep local MCP configuration isolated by ignoring `.mcp.json`, and retain human control over branch merging.

### Experiment Log

| Issue | Milestone |
| --- | --- |
| #1 | Implemented search, filtering, and sorting in `TaskTracker.Core`, with xUnit unit tests. |
| #3 | Created the bilingual README, isolated `.mcp.json`, and documented the PR workflow. |
| #5 | Refactored and renamed the console project to `TaskTracker.App`. |
| #7 | Polished the README with badges, Mermaid diagrams, and experiment logs. |

### Solution Structure (.NET 10)

- `TaskTracker.Core` — domain models (`TaskItem`, `TaskSortField`) and `TaskService` for case-insensitive search, state filtering, and date sorting.
- `TaskTracker.App` — console demonstration application.
- `TaskTracker.Tests` — xUnit unit tests.

### Build and Run

From the repository root:

```sh
dotnet build
dotnet test
dotnet run --project TaskTracker.App
```

---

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

```mermaid
flowchart LR
    I["GitHub Issue (4D)"] --> M["GitHub MCP"] --> A["Агент VS 2026 (ветка)"] --> T["dotnet build & test"] --> P["Pull Request"] --> H["Проверка человеком и Squash Merge"]
```

### Практические выводы

- **Локальный процесс с агентом:** связка Visual Studio 2026 Agent Mode и GitHub MCP — локальная альтернатива облачному процессу Copilot Coding Agent для пользователей Copilot Free.
- **Изменения в рамках задачи:** `.github/copilot-instructions.md` и чётко сформулированные задачи в формате 4D помогают избегать посторонних изменений; самопроверка через `git diff` важна.
- **Безопасная совместная работа:** локальную конфигурацию MCP следует изолировать, добавив `.mcp.json` в `.gitignore`, а слияние веток оставлять под контролем человека.

### Итерации эксперимента

| Issue | Этап |
| --- | --- |
| #1 | Реализация поиска, фильтрации и сортировки в `TaskTracker.Core` и модульные тесты на xUnit. |
| #3 | Двуязычный README, изоляция `.mcp.json` и фиксация правил PR-воркфлоу. |
| #5 | Рефакторинг и переименование консольного проекта в `TaskTracker.App`. |
| #7 | Визуальное обновление README: бейджи, Mermaid-схемы и журнал итераций. |

### Структура решения (.NET 10)

- `TaskTracker.Core` — доменные модели (`TaskItem`, `TaskSortField`) и `TaskService` для поиска без учёта регистра, фильтрации по статусу и сортировки по датам.
- `TaskTracker.App` — консольное демонстрационное приложение.
- `TaskTracker.Tests` — модульные тесты на xUnit.

### Сборка и запуск

Из корневой папки репозитория выполните:

```sh
dotnet build
dotnet test
dotnet run --project TaskTracker.App
```
