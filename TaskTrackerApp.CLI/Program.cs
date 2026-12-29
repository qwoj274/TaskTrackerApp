using System;
using System.IO;
using System.CommandLine;
using TaskTrackerApp.Core.Data;
using TaskTrackerApp.Core.Interactions;


internal class Program
{
    private static int Main(string[] args)
    {
        TrackerInteractions.JsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tasks.json");

        var rootCommand = new RootCommand("Task Tracker CLI App");

        var addCommand = new Command("add", "Adds new task and marks it as Todo.");
        var updateCommand = new Command("update", "Updates task description with specified id.");
        var deleteCommand = new Command("delete", "Deletes task with specified id.");
        var markInProgressCommand = new Command("mark-in-progress", "Marks task with specified id as \"InProgress\"");
        var markDoneCommand = new Command("mark-done", "Marks task with specified id as \"Done\"");
        var listCommand = new Command("list", "Displays all tasks with specified status. If no status flag provided, shows all the existing tasks.");

        var idArg = new Argument<uint>("id")
        {
            Description = "ID of task"
        };

        var descriptionArg = new Argument<string>("description")
        {
            Description = "Description of task"
        };

        descriptionArg.Validators.Add(result =>
        {
            const int maxDescriptionLenght = 20;
            var description = result.GetValue(descriptionArg)!;
            if (description.Length > maxDescriptionLenght)
                result.AddError("Description length cannot be greater than 16 symbols!");
        });

        var taskStatusArg = new Argument<string>("status")
        {
            Description = "Task Status",
            DefaultValueFactory = _ => string.Empty
        };

        taskStatusArg.AcceptOnlyFromAmong("done", "in-progress", "todo", string.Empty);

        addCommand.Add(descriptionArg);
        updateCommand.Add(idArg);
        updateCommand.Add(descriptionArg);
        deleteCommand.Add(idArg);
        markInProgressCommand.Add(idArg);
        markDoneCommand.Add(idArg);
        listCommand.Add(taskStatusArg);

        addCommand.SetAction(parseResult =>
        {
            var description = parseResult.GetValue(descriptionArg)!;
            TrackerInteractions.AddTask(description);
        });

        updateCommand.SetAction(parseResult =>
        {
            var id = parseResult.GetValue(idArg)!;
            var description = parseResult.GetValue(descriptionArg)!;

            TrackerInteractions.UpdateTask(id, description);
        });

        deleteCommand.SetAction(parseResult =>
        {
            var id = parseResult.GetValue(idArg)!;

            TrackerInteractions.DeleteTask(id);
        });

        markInProgressCommand.SetAction(parseResult =>
        {
            var id = parseResult.GetValue(idArg)!;

            TrackerInteractions.MarkTaskInProgress(id);
        });

        markDoneCommand.SetAction(parseResult =>
        {
            var id = parseResult.GetValue(idArg)!;

            TrackerInteractions.MarkTaskDone(id);
        });

        listCommand.SetAction(parseResult =>
        {
            var statusString = parseResult.GetValue(taskStatusArg);

            if (statusString == string.Empty)
                TrackerInteractions.ShowAllTasks();

            else
            {
                TaskStatus? status = statusString switch
                {
                    "done" => TaskStatus.Done,
                    "in-progress" => TaskStatus.InProgress,
                    "todo" => TaskStatus.Todo,
                    _ => null
                };
                if (status is not null)
                    TrackerInteractions.ShowTasksByStatus((TaskStatus)status);
            }
        });

        rootCommand.Add(addCommand);
        rootCommand.Add(updateCommand);
        rootCommand.Add(deleteCommand);
        rootCommand.Add(markDoneCommand);
        rootCommand.Add(markInProgressCommand);
        rootCommand.Add(listCommand);

        return rootCommand.Parse(args).Invoke();
    }
}
