using BlazorAppFinalProject.Data;

namespace BlazorAppFinalProject.Data
{
    public class TasksLib()
    {
        public int ID { get; set; }
        public required string Name { get; set; }
        public required string ShortDescription { get; set; }
        public required string FullDescription { get; set; }
        public string Progress { get; set; } = "Не начато";
        public required bool Urgency { get; set; }
        public required DateTime StartTaskDate { get; set; }
        public required DateTime EndTasktDate { get; set; }
        public required ProjectsLib Project { get; set; }
        public required int ProjectID { get; set; }
        public required ICollection<UsersLib> Users { get; set; }
        public required ICollection<UserTask> UserTasks { get; set; }
        public required ICollection<TaskProject> TaskProjects { get; set; }
    }
}
