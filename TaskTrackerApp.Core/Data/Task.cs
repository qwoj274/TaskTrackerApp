using System;
using System.Text.Json.Serialization;

namespace TaskTrackerApp.Core.Data
{
    public class Task(uint id, string description)
    {
        public uint Id { get; private set; } = id;
        public string Description { get; private set; } = description;

        public TaskStatus Status { get; set; } = TaskStatus.Todo;
        
        [JsonInclude]
        public DateTime CreatedAt { get; private set; } = DateTime.Now;
        [JsonInclude]
        public DateTime? UpdatedAt { get; private set; } = null;

        public void Update(string description)
        {
            Description = description;
            UpdatedAt = DateTime.Now;
        }

        public void ChangeStatus(TaskStatus status)
        {
            if (status == Status)
                return;
            Status = status;
            UpdatedAt = DateTime.Now;
        }

        public static string TaskStatusToString(TaskStatus status) =>
            status switch
            {
                TaskStatus.Done => "Done!",
                TaskStatus.Todo => "TODO",
                TaskStatus.InProgress => "In progress",
                _ => string.Empty
            };
        
    }

}