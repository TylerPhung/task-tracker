using System.Collections.Generic;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Services
{
    public interface ITaskService
    {
        IEnumerable<TaskItem> GetAll();
        TaskItem Create(string title);
        bool Complete(int id);
    }
}
