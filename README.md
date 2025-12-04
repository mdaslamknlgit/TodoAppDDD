DDD domain driven design

1. Architecture Layer Diagram (Clean + DDD)
   
──────────────────────────────────────────────
                 ConsoleApp
            (Presentation / UI Layer)
──────────────────────────────────────────────
                     │
                     ▼
──────────────────────────────────────────────
             Application Layer
      (Use Cases, Application Services)
──────────────────────────────────────────────
                     │
                     ▼
──────────────────────────────────────────────
                Domain Layer
     (Entities, Value Objects, Interfaces)
──────────────────────────────────────────────
                     │
                     ▼
──────────────────────────────────────────────
            Infrastructure Layer
     (EF Core, DbContext, Repositories)
──────────────────────────────────────────────

2. Solution Folder Structure (Your Actual Implementation)

   Todo (Solution Root)
│
├── Todo.ConsoleApp                     ← UI Layer (Presentation)
│   └── Program.cs
│
├── Todo.Application                    ← Application Layer
│   ├── Services
│   │   ├── ITodoService.cs
│   │   └── TodoService.cs
│
├── Todo.Domain                         ← Domain Layer (DDD Core)
│   ├── Entities
│   │   └── TodoItem.cs
│   ├── Repositories
│   │   └── ITodoRepository.cs
│
└── Todo.Infrastructure                 ← Infrastructure Layer
    ├── Data
    │   ├── TodoDbContext.cs
    │   └── TodoDbContextFactory.cs
    ├── Repositories
    │   └── TodoRepository.cs
    └── DependencyInjection.cs




