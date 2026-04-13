using BlazorAppFinalProject.Data;

namespace BlazorAppFinalProject.Data
{
    public class UsersLib()
    {
        public int ID { get; set; }
        public required string Login { get; set; }
        public required string Password { get; set; }
        public required string UserName { get; set; }
        public required string Email { get; set; }
        public ICollection<UserProject>? UserProjects { get; set; }
        public ICollection<TasksLib>? Tasks { get; set; }
        public ICollection<UserTask>? UserTasks { get; set; }
    }
}