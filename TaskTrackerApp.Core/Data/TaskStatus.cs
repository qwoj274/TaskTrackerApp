using System.Runtime.Serialization;

namespace TaskTrackerApp.Core.Data;

public enum TaskStatus
{
    [EnumMember(Value = "TODO")]
    Todo,
    [EnumMember(Value = "In progress")]
    InProgress,
    [EnumMember(Value = "Done!")]
    Done
}