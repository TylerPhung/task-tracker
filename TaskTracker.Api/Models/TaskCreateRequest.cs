using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Api.Models
{
    public class TaskCreateRequest
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;
    }
}
