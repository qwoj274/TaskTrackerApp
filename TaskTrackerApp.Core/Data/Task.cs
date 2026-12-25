using Newtonsoft.Json;

namespace TaskTrackerApp.Core.Data
{
    public class Task(uint id, string description)
    {
        [JsonProperty] public uint Id { get; private set; } = id;
        [JsonProperty] public string Description { get; private set; } = description;

        [JsonProperty]
        public TaskStatus Status
        {
            get;
            set
            {
                field = value;
                UpdatedAt = DateTime.Now;
            }
        } = TaskStatus.Todo;

        [JsonProperty] public DateTime CreatedAt { get; private set; } = DateTime.Now;
        [JsonProperty] public DateTime? UpdatedAt { get; private set; } = null;

        public void Update(string description)
        {
            Description = description;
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