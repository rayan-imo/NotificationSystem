using Microsoft.AspNetCore.Mvc;
using NotificationSystem.Controllers.Dto;
using NotificationSystem.Services;

[Route("api/[controller]")]
[ApiController]
public class TasksController(ITaskService _taskService) : ControllerBase
{
  
    [HttpPost]
    public IActionResult CreateTask(TaskDto dto)
    {
        _taskService.EnqueueTaskCreated(dto.TaskName);
        _taskService.ScheduleReminder(dto.TaskName, dto.DelaySecond);

        return Ok("Task created");
    }

    [HttpPost("recurring")]
    public IActionResult RecurringTask()
    {
        _taskService.StartRecurringCleanup();
        return Ok("Recurring job started");
    }
}