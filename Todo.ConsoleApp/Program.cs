using Microsoft.Extensions.DependencyInjection;
using Todo.Application.Services;
using Todo.Infrastructure;
using Todo.Infrastructure.Data;

var services = new ServiceCollection();

// Add Infrastructure & Application layers
services.AddInfrastructure("Data Source=todo.db");
services.AddScoped<ITodoService, TodoService>();

var provider = services.BuildServiceProvider();
var todoService = provider.GetRequiredService<ITodoService>();

while (true)
{
    Console.Clear();
    Console.WriteLine("=== TODO APPLICATION ===");
    Console.WriteLine("1. Add Todo");
    Console.WriteLine("2. List Todos");
    Console.WriteLine("3. Update Todo");
    Console.WriteLine("4. Mark Complete");
    Console.WriteLine("5. Delete Todo");
    Console.WriteLine("0. Exit");
    Console.Write("\nChoose: ");

    var choice = Console.ReadLine();
    Console.Clear();
    switch (choice)
    {
        case "1":
            Console.Write("Title: ");
            var title = Console.ReadLine() ?? "";
            Console.Write("Description: ");
            var desc = Console.ReadLine() ?? "";
            var created = await todoService.CreateAsync(title, desc);
            Console.WriteLine($"Created: {created.Id}");
            break;

        case "2":
            var todos = await todoService.GetAllAsync();
            foreach (var t in todos)
            {
                Console.WriteLine($"{t.Id} | {t.Title} | Completed: {t.IsCompleted}");
            }
            break;

        case "3":
            Console.Write("Id: ");
            var idU = Guid.Parse(Console.ReadLine()!);
            Console.Write("New Title: ");
            var newTitle = Console.ReadLine() ?? "";
            Console.Write("New Description: ");
            var newDesc = Console.ReadLine() ?? "";
            var updated = await todoService.UpdateAsync(idU, newTitle, newDesc);
            Console.WriteLine(updated ? "Updated." : "Not found.");
            break;

        case "4":
            Console.Write("Id: ");
            var idC = Guid.Parse(Console.ReadLine()!);
            var completed = await todoService.MarkCompletedAsync(idC);
            Console.WriteLine(completed ? "Completed." : "Not found.");
            break;

        case "5":
            Console.Write("Id: ");
            var idD = Guid.Parse(Console.ReadLine()!);
            var deleted = await todoService.DeleteAsync(idD);
            Console.WriteLine(deleted ? "Deleted." : "Not found.");
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }

    Console.WriteLine("\nPress ENTER to continue...");
    Console.ReadLine();
}
