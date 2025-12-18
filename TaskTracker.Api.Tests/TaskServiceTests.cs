using Xunit;
using TaskTracker.Api.Services;
using TaskTracker.Api.Data;
using Microsoft.Extensions.Logging.Abstractions;

namespace TaskTracker.Api.Tests
{
    public class TaskServiceTests
    {
        [Fact]
        public void Create_Adds_Task_With_Id()
        {
            var repo = new InMemoryTaskRepository();
            var logger = NullLogger<TaskService>.Instance;
            var service = new TaskService(repo, logger);

            var created = service.Create(""Test task"");
            Assert.True(created.Id > 0);
            Assert.Equal(""Test task"", created.Title);
        }

        [Fact]
        public void Complete_Marks_Task_As_Completed()
        {
            var repo = new InMemoryTaskRepository();
            var logger = NullLogger<TaskService>.Instance;
            var service = new TaskService(repo, logger);

            var created = service.Create(""To complete"");
            var result = service.Complete(created.Id);
            Assert.True(result);

            var all = service.GetAll();
            var found = System.Linq.Enumerable.FirstOrDefault(all, t => t.Id == created.Id);
            Assert.NotNull(found);
            Assert.True(found.IsCompleted);
        }
    }
}
