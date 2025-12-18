using System.Collections.Generic;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Data
{
    public interface ITaskRepository
    {
        IEnumerable<TaskItem> GetAll();
        TaskItem Add(TaskItem item);
        bool TryMarkComplete(int id);
    }
}
