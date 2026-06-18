namespace NotificationSystem.Services
{
    public interface ITaskService
    {
        public void EnqueueTaskCreated(string taskName);
        public void ScheduleReminder(string taskName,int delaySecond);
        public void StartRecurringCleanup();
    }
}
