using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Data
{
    public class InMemoryTaskRepository : ITaskRepository
    {
        private readonly ConcurrentDictionary<int, TaskItem> _store = new();
        private int _nextId = 0;

        public IEnumerable<TaskItem> GetAll()
        {
            return _store.Values.OrderBy(t => t.Id).ToList();
        }

        public TaskItem Add(TaskItem item)
        {
            var id = Interlocked.Increment(ref _nextId);
            item.Id = id;
            item.CreatedAt = System.DateTime.UtcNow;
            _store[id] = item;
            return item;
        }

        public bool TryMarkComplete(int id)
        {
            if (_store.TryGetValue(id, out var existing))
            {
                var updated = new TaskItem
                {
                    Id = existing.Id,
                    Title = existing.Title,
                    CreatedAt = existing.CreatedAt,
                    IsCompleted = true
                };
                return _store.TryUpdate(id, updated, existing);
            }
            return false;
        }
    }
}
