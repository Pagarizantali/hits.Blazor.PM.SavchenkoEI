using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlazorAppFinalProject.Data
{
    public class ProjectContext(DbContextOptions<ProjectContext> options) : DbContext(options)
    {
        public DbSet<TasksLib> Tasks { get; set; }
        public DbSet<UsersLib> Users { get; set; }
        public DbSet<ProjectsLib> Projects { get; set; }
        public DbSet<UserTask> UserTask { get; set; }
        public DbSet<UserProject> UserProject { get; set; }
        public DbSet<TaskProject> TaskProject { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ProjectsLibConfig());
            modelBuilder.ApplyConfiguration(new TasksLibConfig());
            modelBuilder.ApplyConfiguration(new UsersLibConfig());
            modelBuilder.ApplyConfiguration(new UserProjectConfig());
            modelBuilder.ApplyConfiguration(new UserTaskConfig());
            modelBuilder.ApplyConfiguration(new TaskProjectConfig());
        }
    }

    public class ProjectsLibConfig : IEntityTypeConfiguration<ProjectsLib>
    {
        public void Configure(EntityTypeBuilder<ProjectsLib> builder)
        {
            builder.HasKey(p => p.ID);
            builder.Property(p => p.ID).ValueGeneratedOnAdd();

            builder
                .HasMany(p => p.TasksList)
                .WithOne(t => t.Project)
                .HasForeignKey(t => t.ProjectID)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(p => p.UserProjects)
                .WithOne(up => up.Project)
                .HasForeignKey(up => up.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(p => p.TaskProjects)
                .WithOne(tp => tp.Project)
                .HasForeignKey(tp => tp.ProjectID)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class TasksLibConfig : IEntityTypeConfiguration<TasksLib>
    {
        public void Configure(EntityTypeBuilder<TasksLib> builder)
        {
            builder.HasKey(t => t.ID);
            builder.Property(p => p.ID).ValueGeneratedOnAdd();

            builder
                .HasMany(t => t.Users)
                .WithMany(u => u.Tasks)
                .UsingEntity<UserTask>(
                    j => j
                        .HasOne(ut => ut.User)
                        .WithMany(u => u.UserTasks)
                        .HasForeignKey(ut => ut.UserId)
                        .OnDelete(DeleteBehavior.NoAction),
                    j => j
                        .HasOne(ut => ut.Task)
                        .WithMany(t => t.UserTasks)
                        .HasForeignKey(ut => ut.TaskId)
                        .OnDelete(DeleteBehavior.NoAction)
                );

            builder
                .HasMany(t => t.TaskProjects)
                .WithOne(tp => tp.Task)
                .HasForeignKey(tp => tp.TaskId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class UsersLibConfig : IEntityTypeConfiguration<UsersLib>
    {
        public void Configure(EntityTypeBuilder<UsersLib> builder)
        {
            builder.HasKey(u => u.ID);
            builder.Property(p => p.ID).ValueGeneratedOnAdd();

            builder
                .HasMany(u => u.UserProjects)
                .WithOne(up => up.User)
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(u => u.UserTasks)
                .WithOne(ut => ut.User)
                .HasForeignKey(ut => ut.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class UserProjectConfig : IEntityTypeConfiguration<UserProject>
    {
        public void Configure(EntityTypeBuilder<UserProject> builder)
        {
            builder.HasKey(up => up.ID);
            builder.Property(p => p.ID).ValueGeneratedOnAdd();

            builder
                .HasOne(up => up.User)
                .WithMany(u => u.UserProjects)
                .HasForeignKey(up => up.UserId);

            builder
                .HasOne(up => up.Project)
                .WithMany(p => p.UserProjects)
                .HasForeignKey(up => up.ProjectId);
        }
    }


    public class UserTaskConfig : IEntityTypeConfiguration<UserTask>
    {
        public void Configure(EntityTypeBuilder<UserTask> builder)
        {
            builder.HasKey(ut => ut.ID);
            builder.Property(p => p.ID).ValueGeneratedOnAdd();

            builder
                .HasOne(ut => ut.User)
                .WithMany(u => u.UserTasks)
                .HasForeignKey(ut => ut.UserId);

            builder
                .HasOne(ut => ut.Task)
                .WithMany(t => t.UserTasks)
                .HasForeignKey(ut => ut.TaskId);
        }
    }


    public class TaskProjectConfig : IEntityTypeConfiguration<TaskProject>
    {
        public void Configure(EntityTypeBuilder<TaskProject> builder)
        {
            builder.HasKey(tp => tp.ID);
            builder.Property(p => p.ID).ValueGeneratedOnAdd();

            builder
                .HasOne(tp => tp.Task)
                .WithMany(t => t.TaskProjects)
                .HasForeignKey(tp => tp.TaskId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(tp => tp.Project)
                .WithMany(p => p.TaskProjects)
                .HasForeignKey(tp => tp.ProjectID)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
