namespace BlazorAppFinalProject.Data
{
    public class UserTask()
    {
        public int ID { get; set; }
        public required int UserId { get; set; }
        public required UsersLib User { get; set; }
        public required int TaskId { get; set; }
        public required TasksLib Task { get; set; }
        public required string Role { get; set; }
    }

    public class UserProject()
    {
        public int ID { get; set; }
        public required int UserId { get; set; }
        public required UsersLib User { get; set; }
        public required int ProjectId { get; set; }
        public required ProjectsLib Project { get; set; }
        public required string Role { get; set; }
    }

    public class TaskProject()
    {
        public int ID { get; set; }
        public required int TaskId { get; set; }
        public required TasksLib Task { get; set; }
        public required int ProjectID { get; set; }
        public required ProjectsLib Project { get; set; }
    }
}
