using Task = TaskTrackerApp.Core.Data.Task;
using TaskStatus = TaskTrackerApp.Core.Data.TaskStatus;

namespace TaskTrackerApp.Core
{
    public class TaskTracker(Dictionary<uint, Task>? tasks = null)
    {
        private readonly Dictionary<uint, Task> _tasks = tasks ?? new Dictionary<uint, Task>();

        public void LoadFromArray(Task[] data)
        {
            foreach (var task in data)
            {
                _tasks.Add(task.Id, task);
            }
        }
    
        public void Add(string description)
        {
            var currentId = _tasks.Count > 0 ? _tasks.Keys.Max() : 0;
            var task = new Task(currentId + 1, description);
            _tasks.Add(task.Id, task);
        }

        public bool Update(uint taskId, string description)
        {
            _tasks.TryGetValue(taskId, out var taskToUpdate);
            if (taskToUpdate == null)
                return false;
            taskToUpdate.Update(description);
            return true;
        }

        public bool Delete(uint taskId)
        {
            return _tasks.Remove(taskId);
        }

        public bool Mark(uint taskId, TaskStatus status)
        {
            _tasks.TryGetValue(taskId, out var taskToMark);
            if (taskToMark == null)
                return false;
            taskToMark.ChangeStatus(status);
            return true;
        }

        public Task? GetTask(uint id)
        {
            _tasks.TryGetValue(id, out var task);
            return task;
        }

        public Task[] GetTasks()
        {
            return [.. _tasks.Values];
        }
        public Task[] GetTasksByStatus(TaskStatus status)
        {
            return [.. _tasks.Values.Where(t => t.Status == status)];
        }
    }
}

