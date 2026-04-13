using Microsoft.CodeAnalysis;
using BlazorAppFinalProject.Data;
using System.Diagnostics.Metrics;

namespace BlazorAppFinalProject.Data
{
    public class ProjectsLib()
    {
        public int ID { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public readonly DateTime CreateDate;
        public DateTime? LastUpdateDate { get; set; }
        public required DateTime StartProjectDate { get; set; }
        public required DateTime EndProjectDate { get; set; }
        public ICollection<TasksLib>? TasksList { get; set; }
        public ICollection<UserProject>? UserProjects { get; set; }
        public  ICollection<TaskProject>? TaskProjects { get; set; }
    }
}
