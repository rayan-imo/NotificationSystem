using Hangfire;
using Microsoft.AspNetCore.SignalR;
using NotificationSystem.Hubs;

namespace NotificationSystem.Services
{
    public class TaskService(IHubContext<NotificationHub> _hubContext) : ITaskService
    {
        public void EnqueueTaskCreated(string taskName)
        {
            if (string.IsNullOrWhiteSpace(taskName))
                throw new ArgumentException("Task name is required");

            BackgroundJob.Enqueue(() => ProcessTaskCreated(taskName));
        }

        public void ScheduleReminder(string taskName, int delaySecond)
        {
            if (string.IsNullOrWhiteSpace(taskName))
                throw new ArgumentException("Task name is required");

            if (delaySecond <= 0)
                throw new ArgumentException("Delay must be greater than 0");

            BackgroundJob.Schedule(() => SendReminder(taskName), TimeSpan.FromSeconds(delaySecond));
        }

        public void StartRecurringCleanup()
        {
            RecurringJob.AddOrUpdate(
                "cleanup-job", () =>SendCleanupNotification(), Cron.Minutely());
        }

        // Helper Methods
        public async Task ProcessTaskCreated(string taskName)
        {
            await _hubContext.Clients.All.SendAsync( "ReceiveNotification",$"Task {taskName} has been created and processed!");
        }

        public async Task SendReminder(string taskName)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveNotification",$"Reminder Task {taskName} is due soon");
        }

        public async Task SendCleanupNotification()
        {
            await _hubContext.Clients.All.SendAsync( "ReceiveNotification", " Recurring cleanup executed");
        }
    }
}
