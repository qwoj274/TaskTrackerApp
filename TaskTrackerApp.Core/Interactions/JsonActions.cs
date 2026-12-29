using System.IO;
using System.Text.Json;
using TaskTrackerApp.Core.Data;

namespace TaskTrackerApp.Core.Interactions;

public static class JsonActions
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, IndentSize = 4};
    
    public static Task[] LoadData(string filePath)
    {
        if (!Path.Exists(filePath))
            return [];

        using var reader = new StreamReader(filePath);
        var taskInfo = JsonSerializer.Deserialize<Task[]>(reader.ReadToEnd()) ?? [];

        return taskInfo;
    }

    public static void SaveData(Task[] tasks, string filePath)
    {
        var jsonData = JsonSerializer.Serialize(tasks, Options);
        using var writer = new StreamWriter(filePath);
        writer.Write(jsonData);
    }
}