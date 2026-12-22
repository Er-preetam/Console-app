# Task & Project Tracker (C# Console App)

> **Practice copy: this version contains 10 deliberate bugs.** It was made from the
> working TaskTracker project for debugging practice. It builds and starts normally, but
> several features misbehave and 7 of the 26 unit tests fail. The bugs and their fixes are
> listed in the separate document "Task Tracker: 10 bugs and solutions". The rest of this
> README describes how the working version behaves.

A console application that helps small teams organise their work (Scenario 3).
Users can create tasks with unique IDs, due dates, priorities and assignees, move
them through the statuses **To-do → In progress → Done**, search and sort them,
and export a report of overdue and upcoming tasks. Tasks are saved to a JSON file,
so nothing is lost between sessions, and important actions are written to a log file.

## Features

| Menu option | What it does |
|---|---|
| 1. List all tasks | Shows every task (each task type prints its own extra details) |
| 2. Add a task | Creates a Task, Bug or Feature with title, assignee, due date and priority |
| 3. Update task status | Changes a task to ToDo, InProgress or Done (logged) |
| 4. Edit task details | Changes title, assignee, due date or priority |
| 5. Delete a task | Removes a task after confirmation |
| 6. Search tasks | By ID (**binary search**) or by keyword in title/assignee/type (**linear search**) |
| 7. Sort tasks | By priority or deadline using a manual **insertion sort**, then times it against the built-in `List.Sort` |
| 8. Overdue & upcoming | Lists tasks past their due date and tasks due in the next 7 days |
| 9. Export report | Writes overdue and upcoming tasks to `report.csv` |

## How to run

**Requirements:** .NET 8 SDK (included with Visual Studio 2022 17.8 or later).

**Visual Studio**
1. Open `TaskTracker.sln`.
2. Right-click the **TaskTracker** project → *Set as Startup Project*.
3. Press **F5** (or Ctrl+F5) to run.
4. Run the tests from **Test → Test Explorer → Run All**.

**Command line**
```bash
dotnet run --project TaskTracker
dotnet test
```

### Data files
The app keeps its files in a `Data` folder next to the program
(`TaskTracker/bin/Debug/net8.0/Data/`):

| File | Purpose |
|---|---|
| `tasks.json` | All tasks (sample data is copied here on first build) |
| `log.txt` | Log of actions: start-up, task created, status updated, errors |
| `report.csv` | Overdue/upcoming report created by menu option 9 |

`SampleOutput/` contains an example `log.txt` and `report.csv` from a test run.

## Project structure

```
TaskTracker.sln
├── TaskTracker/                 Main console application
│   ├── Program.cs               One line: starts the app
│   ├── TrackerApp.cs            Creates the objects and connects them
│   ├── Models/                  TaskItem (abstract), StandardTask, BugTask, FeatureTask, enums
│   ├── Interfaces/              IRepository<T>, ILogger, ISortStrategy, IReportExporter
│   ├── Repositories/            JsonTaskRepository (JSON load/save)
│   ├── Logging/                 FileLogger (Singleton)
│   ├── Factories/               TaskItemFactory (Factory)
│   ├── Strategies/              PrioritySortStrategy, DueDateSortStrategy (Strategy)
│   ├── Algorithms/              Insertion sort, linear search, binary search
│   ├── Reports/                 CsvReportExporter
│   ├── Services/                TaskService (business logic)
│   ├── UI/                      ConsoleMenu, InputHelper
│   ├── Exceptions/              TaskNotFoundException, DataStoreException
│   └── Data/tasks.json          Sample data
└── TaskTracker.Tests/           xUnit test project (26 tests)
```

## Design choices

### Object-oriented principles
- **Classes & encapsulation:** each class has one job (menu, business logic, storage, logging).
  `TaskItem` validates its own data, for example the `Title` cannot be empty and
  `StoryPoints` must be 1 to 100. `Program.cs` is a single line.
- **Inheritance:** `StandardTask`, `BugTask` and `FeatureTask` inherit from the abstract `TaskItem`.
  `BugTask` adds `AffectedArea`; `FeatureTask` adds `StoryPoints`.
- **Polymorphism:** `TypeName` is abstract and `GetDetails()` is virtual. The menu calls
  `task.GetDetails()` on any task and the correct version runs for each type.
- **Interfaces:** `IRepository<T>`, `ILogger`, `ISortStrategy` and `IReportExporter`.
  `TaskService` only depends on interfaces, which makes it easy to test with a fake logger.

### Collections and generics
- `List<TaskItem>` holds the tasks, `HashSet<int>` detects duplicate IDs while loading.
- `IRepository<T>`, `SortAlgorithms.InsertionSort<T>`, `SearchAlgorithms.BinarySearch<T>` and
  `InputHelper.ReadEnum<T>` are generic, so they work with any type.

### Persistence and error handling
- Tasks are saved as JSON with `System.Text.Json`. A `"type"` field (polymorphic
  serialization) makes sure a Bug is loaded back as a `BugTask`.
- The file is saved after every change, so a crash cannot lose earlier work.
- **Missing file:** the app starts with an empty list and logs it.
- **Malformed file:** the bad file is copied to `tasks.json.corrupt.bak`, the error is logged,
  and the app starts with an empty list instead of crashing.
- **Invalid input:** `InputHelper` keeps asking until the number, date (`yyyy-MM-dd`) or menu
  choice is valid. Expected errors (unknown ID, empty title, same status) are caught in the
  menu loop and shown in red.
- Custom exceptions: `TaskNotFoundException` and `DataStoreException`.

### Algorithms
- **Linear search** (O(n)) – keyword search, overdue and upcoming lists.
- **Binary search** (O(log n)) – find a task by ID. It works because the repository keeps
  tasks in ID order (IDs only ever go up).
- **Insertion sort** (O(n²), stable) – sort by priority or deadline. Menu option 7 times it
  against the built-in `List.Sort` (introsort, O(n log n)) on the real task data and checks
  that both give the same order. Insertion sort is fine for a small team's task list, but the
  built-in sort scales better for large lists.

### Design patterns
| Pattern | Where | Why |
|---|---|---|
| **Repository** | `IRepository<T>`, `JsonTaskRepository` | Hides how data is stored. Switching to a database would only need a new class. |
| **Singleton** | `FileLogger.Instance` | One shared log file for the whole app; a private constructor stops extra copies. |
| **Factory** | `TaskItemFactory.Create(kind, …)` | One place decides which subclass to build, so the menu never uses `new BugTask()`. |
| **Strategy** | `ISortStrategy`, `PrioritySortStrategy`, `DueDateSortStrategy` | Sort orders are swappable; adding a new order needs no change to the sort code. |

## Testing
The `TaskTracker.Tests` xUnit project has 26 tests (including theory cases) covering:
- the factory creating the correct subclass and rejecting an empty title,
- insertion sort order and that it matches the built-in sort on 200 random tasks,
- binary search (found / not found) and linear search,
- overdue and upcoming rules, polymorphic `GetDetails()`, story point validation,
- saving and reloading JSON (types kept), unique IDs, missing file and malformed file,
- status updates (with logging), unknown ID exception, keyword search, CSV export and escaping.

## UML diagrams

### Class diagram
```mermaid
classDiagram
    direction LR

    class TaskItem {
        <<abstract>>
        +int Id
        +string Title
        +string Assignee
        +DateTime DueDate
        +Priority Priority
        +WorkStatus Status
        +DateTime CreatedOn
        +string TypeName*
        +IsOverdue(today) bool
        +IsUpcoming(today, days) bool
        +GetDetails() string
    }
    class StandardTask
    class BugTask {
        +string AffectedArea
        +GetDetails() string
    }
    class FeatureTask {
        +int StoryPoints
        +GetDetails() string
    }
    TaskItem <|-- StandardTask
    TaskItem <|-- BugTask
    TaskItem <|-- FeatureTask

    class IRepository~T~ {
        <<interface>>
        +GetAll() IReadOnlyList~T~
        +GetById(id) T
        +Add(item)
        +Update(item)
        +Delete(id) bool
        +Load()
        +Save()
    }
    class JsonTaskRepository {
        -List~TaskItem~ _tasks
        -string _filePath
    }
    IRepository~T~ <|.. JsonTaskRepository
    JsonTaskRepository o-- TaskItem

    class ILogger {
        <<interface>>
        +Info(message)
        +Error(message)
    }
    class FileLogger {
        <<singleton>>
        +FileLogger Instance$
        +string LogFilePath
    }
    ILogger <|.. FileLogger

    class ISortStrategy {
        <<interface>>
        +string Name
        +Compare(a, b) int
    }
    class PrioritySortStrategy
    class DueDateSortStrategy
    ISortStrategy <|.. PrioritySortStrategy
    ISortStrategy <|.. DueDateSortStrategy

    class IReportExporter {
        <<interface>>
        +Export(tasks, path, today, days) int
    }
    class CsvReportExporter
    IReportExporter <|.. CsvReportExporter

    class TaskItemFactory {
        <<static>>
        +Create(kind, title, assignee, due, priority)$ TaskItem
    }
    TaskItemFactory ..> TaskItem : creates

    class TaskService {
        +AddTask(task) TaskItem
        +FindById(id) TaskItem
        +Search(keyword) List~TaskItem~
        +UpdateStatus(id, status)
        +UpdateDetails(...)
        +DeleteTask(id)
        +Sort(strategy, useManual) List~TaskItem~
        +CompareSorts(strategy) SortComparison
        +ExportReport(path, today, days) int
    }
    TaskService --> IRepository~T~
    TaskService --> ILogger
    TaskService --> IReportExporter
    TaskService ..> ISortStrategy
    TaskService ..> SortAlgorithms
    TaskService ..> SearchAlgorithms

    class SortAlgorithms {
        <<static>>
        +InsertionSort~T~(items, compare)$
    }
    class SearchAlgorithms {
        <<static>>
        +LinearSearch~T~(items, isMatch)$ List~T~
        +BinarySearch~T~(sorted, key, getKey)$ int
    }

    class ConsoleMenu {
        +Run(startMessage)
    }
    ConsoleMenu --> TaskService
    ConsoleMenu ..> TaskItemFactory
    ConsoleMenu ..> InputHelper
    class InputHelper {
        <<static>>
    }
```

### Sequence diagram: creating a task
```mermaid
sequenceDiagram
    actor User
    participant Menu as ConsoleMenu
    participant Input as InputHelper
    participant Factory as TaskItemFactory
    participant Service as TaskService
    participant Repo as JsonTaskRepository
    participant Log as FileLogger

    User->>Menu: choose "2. Add a task"
    Menu->>Input: ReadEnum / ReadRequired / ReadDate
    Input-->>Menu: kind, title, assignee, due date, priority
    Menu->>Factory: Create(kind, title, assignee, due, priority)
    Factory-->>Menu: new BugTask / FeatureTask / StandardTask
    Menu->>Service: AddTask(task)
    Service->>Repo: Add(task)
    Note right of Repo: assigns next unique ID
    Service->>Repo: Save()
    Repo->>Repo: serialize list to tasks.json
    Service->>Log: Info("Task created: #7 ...")
    Log->>Log: append line to log.txt
    Service-->>Menu: task
    Menu-->>User: "Task #7 created."
```

### Sequence diagram: updating a task's status
```mermaid
sequenceDiagram
    actor User
    participant Menu as ConsoleMenu
    participant Service as TaskService
    participant Repo as JsonTaskRepository
    participant Log as FileLogger

    User->>Menu: choose "3. Update task status", enter ID and new status
    Menu->>Service: UpdateStatus(id, status)
    Service->>Service: FindById(id) using binary search
    alt ID not found
        Service-->>Menu: throw TaskNotFoundException
        Menu-->>User: red error message, back to menu
    else found
        Service->>Repo: Update(task) and Save()
        Service->>Log: Info("Status updated: #id ToDo -> InProgress")
        Menu-->>User: "Task #id is now InProgress."
    end
```

## Still to do by the student
These parts of the assignment cannot be generated and must be done by you:
- **GitHub repository with regular commits** – push this solution and commit as you work.
- **Agile board** (Trello or similar) with screenshots in the design document.
- **Screenshots** of the app, the UML diagrams and the passing tests (Test Explorer).
- **Debugging reflection** with Visual Studio debugger screenshots (breakpoints, watch window, call stack).
- **Screencast video** explaining and justifying the design patterns.
