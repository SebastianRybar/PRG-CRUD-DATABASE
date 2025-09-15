using Microsoft.EntityFrameworkCore;
using PRG.Data;
using PRG.Models;

void CreateTask(SomethingWithTasks context)
{
    Console.Write("Enter title: ");
    string title = Console.ReadLine() ?? "";
    Console.Write("Enter description: ");
    string description = Console.ReadLine() ?? "";
    var task = new ToDoTasks { Title = title, Description = description, IsCompleted = false };
    context.Task.Add(task);
    context.SaveChanges();
    Console.WriteLine("Task created.");
    Console.WriteLine($"ID: {task.Id}");
}

void ReadTasks(SomethingWithTasks context)
{
    var tasks = context.Task.ToList();
    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks found.");
        return;
    }
    foreach (var task in tasks)
    {
        Console.WriteLine($"ID: {task.Id}, Title: {task.Title}, Description: {task.Description}, IsCompleted: {task.IsCompleted}");
    }
}

void UpdateTask(SomethingWithTasks context)
{
    Console.Write("Enter task ID to update: ");
    if (!int.TryParse(Console.ReadLine(), out int id)) return;
    var task = context.Task.Find(id);
    if (task == null)
    {
        Console.WriteLine("Task not found.");
        return;
    }
    Console.Write($"New title (leave blank to keep '{task.Title}'): ");
    string? title = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(title)) task.Title = title;
    Console.Write($"New description (leave blank to keep '{task.Description}'): ");
    string? description = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(description)) task.Description = description;
    Console.Write($"Is completed? (y/n, leave blank to keep '{task.IsCompleted}'): ");
    string? completed = Console.ReadLine();
    if (completed?.ToLower() == "y") task.IsCompleted = true;
    else if (completed?.ToLower() == "n") task.IsCompleted = false;
    context.SaveChanges();
    Console.WriteLine("Task updated.");
}

void DeleteTask(SomethingWithTasks context)
{
    Console.Write("Enter task ID to delete: ");
    if (!int.TryParse(Console.ReadLine(), out int id)) return;
    var task = context.Task.Find(id);
    if (task == null)
    {
        Console.WriteLine("Task not found.");
        return;
    }
    context.Task.Remove(task);
    context.SaveChanges();
    Console.WriteLine("Task deleted.");
}

void MainMenu(SomethingWithTasks context)
{
    while (true)
    {
        Console.WriteLine("\n--- ToDoTasks CRUD Menu ---");
        Console.WriteLine("1. Create Task");
        Console.WriteLine("2. Read Tasks");
        Console.WriteLine("3. Update Task");
        Console.WriteLine("4. Delete Task");
        Console.WriteLine("5. Exit");
        Console.Write("Select option: ");
        string? input = Console.ReadLine();
        switch (input)
        {
            case "1": CreateTask(context); break;
            case "2": ReadTasks(context); break;
            case "3": UpdateTask(context); break;
            case "4": DeleteTask(context); break;
            case "5": return;
            default: Console.WriteLine("Invalid option."); break;
        }
    }
}

using (var context = new SomethingWithTasks())
{
    MainMenu(context);
}
