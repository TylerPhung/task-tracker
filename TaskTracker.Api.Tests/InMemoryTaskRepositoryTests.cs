using Xunit;
using TaskTracker.Api.Data;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Tests
{
    public class InMemoryTaskRepositoryTests
    {
        [Fact]
        public void Add_Assigns_AutoIncrementId()
        {
            var repo = new InMemoryTaskRepository();
            var item = new TaskItem { Title = ""one"" };
            var a = repo.Add(item);
            var b = repo.Add(new TaskItem { Title = ""two"" });
            Assert.True(a.Id > 0);
            Assert.Equal(a.Id + 1, b.Id);
        }

        [Fact]
        public void TryMarkComplete_Updates_Existing()
        {
            var repo = new InMemoryTaskRepository();
            var item = repo.Add(new TaskItem { Title = ""task"" });
            var ok = repo.TryMarkComplete(item.Id);
            Assert.True(ok);
            var all = repo.GetAll();
            var found = System.Linq.Enumerable.FirstOrDefault(all, t => t.Id == item.Id);
            Assert.NotNull(found);
            Assert.True(found.IsCompleted);
        }
    }
}
