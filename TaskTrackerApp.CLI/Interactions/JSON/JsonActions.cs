using Task = TaskTrackerApp.Core.Data.Task;
using System.Text.Json;

namespace TaskTrackerApp.CLI.Interactions.JSON;

public static class JsonActions
{
    public static Task[] LoadData(string filePath)
    {
        Task[] taskInfo;
        
        if (!Path.Exists(filePath))
            return [];
        
        using (var reader = new StreamReader(filePath))
        {
            taskInfo = JsonSerializer.Deserialize<Task[]>(reader.ReadToEnd()) ?? [];
        }

        return taskInfo;
    }

    public static void SaveData(Task[] tasks, string filePath)
    {
        var jsonData = JsonSerializer.Serialize(tasks);
        using (var writer = new StreamWriter(filePath))
        {
            writer.Write(jsonData);
        }
    }
}