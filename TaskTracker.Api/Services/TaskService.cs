using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using TaskTracker.Api.Data;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;
        private readonly ILogger<TaskService> _logger;

        public TaskService(ITaskRepository repo, ILogger<TaskService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public IEnumerable<TaskItem> GetAll()
        {
            _logger.LogInformation(""Fetching all tasks"");
            return _repo.GetAll();
        }

        public TaskItem Create(string title)
        {
            var item = new TaskItem
            {
                Title = title,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };
            var added = _repo.Add(item);
            _logger.LogInformation(""Created task {Id}"", added.Id);
            return added;
        }

        public bool Complete(int id)
        {
            _logger.LogInformation(""Marking task {Id} as complete"", id);
            return _repo.TryMarkComplete(id);
        }
    }
}
