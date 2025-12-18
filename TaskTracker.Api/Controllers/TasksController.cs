using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TaskTracker.Api.Models;
using TaskTracker.Api.Services;
using System.Collections.Generic;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route(""tasks"")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;
        private readonly ILogger<TasksController> _logger;

        public TasksController(ITaskService service, ILogger<TasksController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<ApiResponse<IEnumerable<TaskItem>>> Get()
        {
            var tasks = _service.GetAll();
            return Ok(ApiResponse<IEnumerable<TaskItem>>.Ok(tasks));
        }

        [HttpPost]
        public ActionResult<ApiResponse<TaskItem>> Post([FromBody] TaskCreateRequest req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<TaskItem>.Fail(""Validation failed: title is required and must be 1-200 chars.""));
            }

            var created = _service.Create(req.Title);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, ApiResponse<TaskItem>.Ok(created));
        }

        [HttpPut(""{id}/complete"")]
        public ActionResult<ApiResponse<object>> Complete([FromRoute] int id)
        {
            var ok = _service.Complete(id);
            if (!ok)
            {
                return NotFound(ApiResponse<object>.Fail($""Task with id {id} not found.""));
            }
            return Ok(ApiResponse<object>.Ok(new { id }));
        }
    }
}
