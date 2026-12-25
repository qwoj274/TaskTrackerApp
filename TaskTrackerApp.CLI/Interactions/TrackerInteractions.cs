using Spectre.Console;
using TaskTrackerApp.Core;
using TaskTrackerApp.CLI.Interactions.JSON;
using TaskStatus = TaskTrackerApp.Core.Data.TaskStatus;
using Task = TaskTrackerApp.Core.Data.Task;

namespace TaskTrackerApp.CLI.Interactions;

public static class TrackerInteractions
{
    public static string JsonFilePath { get; set; } = string.Empty;
    private static readonly TaskTracker Tracker = new TaskTracker();
    
    public static void AddTask(string description)
    {
        Tracker.LoadFromArray(JsonActions.LoadData(JsonFilePath));
        Tracker.Add(description);
        JsonActions.SaveData(Tracker.GetTasks(), JsonFilePath);
    }

    public static void UpdateTask(uint id, string description)
    {
        var data = JsonActions.LoadData(JsonFilePath);
        Tracker.LoadFromArray(data);
        Tracker.Update(id, description);
        JsonActions.SaveData(Tracker.GetTasks(), JsonFilePath);
    }

    public static void DeleteTask(uint id)
    {
        var data = JsonActions.LoadData(JsonFilePath);
        Tracker.LoadFromArray(data);
        Tracker.Delete(id);
        JsonActions.SaveData(Tracker.GetTasks(), JsonFilePath);
    }

    public static void MarkTaskInProgress(uint id)
    {
        var data = JsonActions.LoadData(JsonFilePath);
        Tracker.LoadFromArray(data);
        Tracker.Mark(id, TaskStatus.InProgress);
        JsonActions.SaveData(Tracker.GetTasks(), JsonFilePath);
    }

    public static void MarkTaskDone(uint id)
    {
        var data = JsonActions.LoadData(JsonFilePath);
        Tracker.LoadFromArray(data);
        Tracker.Mark(id, TaskStatus.Done);
        JsonActions.SaveData(Tracker.GetTasks(), JsonFilePath);
    }

    public static void ShowAllTasks()
    {
        Tracker.LoadFromArray(JsonActions.LoadData(JsonFilePath));
        var table = new Table();
        table.Border(TableBorder.Minimal);
        table.AddColumns("ID", "Description", "Status", "Created at", "Updated at");
        foreach (var task in Tracker.GetTasks())
        {
            table.AddRow(task.Id.ToString(), task.Description, Task.TaskStatusToString(task.Status), task.CreatedAt.ToString(), task.UpdatedAt.ToString() ?? "Not updated yet.");
        }
        AnsiConsole.Write(table);
    }

    public static void ShowTasksByStatus(TaskStatus status)
    {
        Tracker.LoadFromArray(JsonActions.LoadData(JsonFilePath));
        var table = new Table();
        table.Border(TableBorder.Minimal);
        table.AddColumns("ID", "Description", "Created at", "Updated at");
        foreach (var task in Tracker.GetTasksByStatus(status))
        {
            table.AddRow(task.Id.ToString(), task.Description, task.CreatedAt.ToString(), task.UpdatedAt.ToString() ?? "Not updated yet.");
        }
        AnsiConsole.Write(table);
    }
}