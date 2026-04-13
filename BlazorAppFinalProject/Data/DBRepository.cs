using Microsoft.EntityFrameworkCore;

    namespace BlazorAppFinalProject.Data
    {
    public class DBRepository(ProjectContext projectContext)
    {
        private readonly ProjectContext _projectContext = projectContext;

        // Метод для создания проекта с пользователями
        public async Task CreateProjectAsync(
            string name,
            DateTime startProjectDate,
            DateTime endProjectDate,
            Dictionary<UsersLib, string> projectUsers,
            string description)
        {
            // Создание проекта
            var project = new ProjectsLib
            {
                Name = name,
                StartProjectDate = startProjectDate,
                EndProjectDate = endProjectDate,
                Description = description
            };

            // Добавление проекта в контекст
            await _projectContext.Projects.AddAsync(project);
            await _projectContext.SaveChangesAsync();

            // Добавление пользователей в проект с ролями
            foreach (var userRole in projectUsers)
            {
                var userProject = new UserProject
                {
                    UserId = userRole.Key.ID,
                    ProjectId = project.ID,
                    Role = userRole.Value,
                    User = userRole.Key,
                    Project = project
                };
                await _projectContext.UserProject.AddAsync(userProject); // Добавляем в контекст
            }

            // Сохраняем все изменения
            await _projectContext.SaveChangesAsync();
        }

        // Метод для создания задачи с пользователями
        public async Task CreateTaskAsync(
            string name,
            string shortDescription,
            string fullDescription,
            bool urgency,
            DateTime startTaskDate,
            DateTime endTaskDate,
            ProjectsLib project,
            Dictionary<UsersLib, string> taskUsers)
        {
            // Создание задачи
            var task = new TasksLib
            {
                Name = name,
                ShortDescription = shortDescription,
                FullDescription = fullDescription,
                Urgency = urgency,
                StartTaskDate = startTaskDate,
                EndTasktDate = endTaskDate,
                Project = project,
                ProjectID = project.ID,
                Users = [],
                UserTasks = [],
                TaskProjects = []
            };

            // Добавление задачи в контекст
            await _projectContext.Tasks.AddAsync(task);
            await _projectContext.SaveChangesAsync();

            // Добавление пользователей к задаче с ролями
            foreach (var userRole in taskUsers)
            {
                var userTask = new UserTask
                {
                    UserId = userRole.Key.ID,
                    TaskId = task.ID,
                    Role = userRole.Value,
                    User = userRole.Key,
                    Task = task
                };
                await _projectContext.UserTask.AddAsync(userTask);
            }

            // Связываем задачу с проектом
            var taskProject = new TaskProject
            {
                TaskId = task.ID,
                ProjectID = project.ID,
                Task = task,
                Project = project
            };
            await _projectContext.TaskProject.AddAsync(taskProject);

            // Сохраняем изменения
            await _projectContext.SaveChangesAsync();
        }

        // Метод для создания пользователя
        public async Task<int> CreateUserAsync(string login, string password, string userName, string email)
        {
            // Создание пользователя
            var user = new UsersLib
            {
                Login = login,
                Password = password,
                UserName = userName,
                Email = email
            };

            // Добавление пользователя в контекст
            await _projectContext.Users.AddAsync(user);
            await _projectContext.SaveChangesAsync();

            return user.ID;
        }

        // Метод обновления экземпляров
        public async Task Update(object entity, string propertyName, object newValue)
        {
            // Получаем тип объекта (экземпляра класса)
            var entityType = entity.GetType();

            // Находим свойство с указанным именем
            var property = entityType.GetProperty(propertyName);

            // Проверка, если свойство найдено и оно доступно для записи (не readonly и не статичное)
            if (property != null && property.CanWrite)
            {
                // Преобразуем значение (если нужно) и обновляем свойство
                property.SetValue(entity, Convert.ChangeType(newValue, property.PropertyType));

                // Если entity является экземпляром класса, обрабатываем его и сохраняем изменения в контексте
                _projectContext.Entry(entity).State = EntityState.Modified;

                await _projectContext.SaveChangesAsync();
            }
            else
            {
                throw new ArgumentException($"Свойство {propertyName} не найдено или оно не доступно для записи.");
            }
        }


        // Метод для удаления проекта
        public async Task DeleteProjectAsync(int projectId)
        {
            var project = await _projectContext.Projects
                .Include(p => p.TasksList)
                .Include(p => p.UserProjects)
                .Include(p => p.TaskProjects)
                .FirstOrDefaultAsync(p => p.ID == projectId);

            if (project != null)
            {
                // Проверка на наличие задач
                if (project.TasksList != null && project.TasksList.Count > 0)
                {
                    foreach (var task in project.TasksList)
                    {
                        // Удаляем задачу и её связи
                        await DeleteTaskAsync(task.ID);
                    }
                }

                // Удаляем все связи с пользователями в проекте
                var userProjects = _projectContext.UserProject.Where(up => up.ProjectId == projectId);
                var taskProjects = _projectContext.TaskProject.Where(tp => tp.ProjectID == projectId);

                _projectContext.UserProject.RemoveRange(userProjects);
                _projectContext.TaskProject.RemoveRange(taskProjects);

                // Удаляем сам проект
                _projectContext.Projects.Remove(project);

                // Сохраняем все изменения в базе данных
                await _projectContext.SaveChangesAsync();
            }
        }

        // Метод для удаления пользователя
        public async Task DeleteUserAsync(int userId)
        {
            var user = await _projectContext.Users
                .Include(u => u.UserProjects)
                .Include(u => u.UserTasks)
                .FirstOrDefaultAsync(u => u.ID == userId);

            if (user != null)
            {
                // Удаляем все записи в промежуточных таблицах
                var userProjects = _projectContext.UserProject.Where(up => up.UserId == userId);
                var userTasks = _projectContext.UserTask.Where(ut => ut.UserId == userId);

                _projectContext.UserProject.RemoveRange(userProjects);
                _projectContext.UserTask.RemoveRange(userTasks);

                // Удаляем самого пользователя
                _projectContext.Users.Remove(user);

                await _projectContext.SaveChangesAsync();
            }
        }

        // Метод для удаления задачи
        public async Task DeleteTaskAsync(int taskId)
        {
            var task = await _projectContext.Tasks
                .Include(t => t.TaskProjects)
                .Include(t => t.UserTasks)
                .FirstOrDefaultAsync(t => t.ID == taskId);

            if (task != null)
            {
                // Удаляем все записи в промежуточных таблицах
                var taskProjects = _projectContext.TaskProject.Where(tp => tp.TaskId == taskId);
                var userTasks = _projectContext.UserTask.Where(ut => ut.TaskId == taskId);

                _projectContext.TaskProject.RemoveRange(taskProjects);
                _projectContext.UserTask.RemoveRange(userTasks);

                // Удаляем саму задачу
                _projectContext.Tasks.Remove(task);

                await _projectContext.SaveChangesAsync();
            }
        }

        // Метод для удаления пользователя из задачи
        public async Task DeleteUserFromTaskAsync(int userId, int taskId)
        {
            var userTask = await _projectContext.UserTask
                .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TaskId == taskId);

            if (userTask != null)
            {
                _projectContext.UserTask.Remove(userTask);
                await _projectContext.SaveChangesAsync();
            }
        }


        // Метод для удаления пользователя из проекта
        public async Task DeleteUserFromProjectAsync(int userId, int projectId)
        {
            // Удаление пользователя из всех задач проекта
            var userTasks = await _projectContext.UserTask
                .Where(ut => ut.UserId == userId && ut.Task.ProjectID == projectId)
                .ToListAsync();

            _projectContext.UserTask.RemoveRange(userTasks);

            // Удаление пользователя из проекта (таблица UserProject)
            var userProject = await _projectContext.UserProject
                .FirstOrDefaultAsync(up => up.UserId == userId && up.ProjectId == projectId);

            if (userProject != null)
            {
                _projectContext.UserProject.Remove(userProject);
            }

            // Сохраняем изменения
            await _projectContext.SaveChangesAsync();
        }


        // Метод для получения проектов пользователя
        public async Task<List<ProjectsLib>> GetProjectsForUserAsync(int userId)
        {
            // Получаем ID всех проектов, связанных с пользователем
            var projectIds = await _projectContext.UserProject
                .Where(up => up.UserId == userId)
                .Select(up => up.ProjectId)
                .ToListAsync();

            // Загружаем проекты с этими ID
            var projects = await _projectContext.Projects
                .Where(p => projectIds.Contains(p.ID))
                .ToListAsync();

            return projects;
        }

        // Метод для получения проекта по ID
        public async Task<ProjectsLib?> GetProjectByIdAsync(int projectId)
        {
            return await _projectContext.Projects
                .FirstOrDefaultAsync(p => p.ID == projectId);
        }

        // Метод для получения участников проекта
        public async Task<List<UsersLib>> GetProjectParticipantsAsync(int projectId)
        {
            // Получаем участников проекта через таблицу UserProject
            var participants = await _projectContext.UserProject
                .Where(up => up.ProjectId == projectId)
                .Select(up => up.User)
                .ToListAsync();

            return participants;
        }

        // Метод для получения задач проекта
        public async Task<List<TasksLib>> GetProjectTasksAsync(int projectId)
        {
            // Получаем задачи проекта через таблицу TaskProject
            var tasks = await _projectContext.TaskProject
                .Where(tp => tp.ProjectID == projectId)
                .Select(tp => tp.Task)
                .ToListAsync();

            return tasks;
        }

        public async Task<UsersLib?> GetUserByIdAsync(int userId)
        {
            return await _projectContext.Users
                .FirstOrDefaultAsync(u => u.ID == userId);
        }

        public async Task<UsersLib?> GetUserByLoginAsync(string login)
        {
            // Получаем список пользователей из базы данных
            var users = await _projectContext.Users
                                       .Where(u => u.Login != null) // Обеспечиваем, что логин не null
                                       .ToListAsync(); // Загружаем все пользователи в память

            // Выполняем сравнение строк в памяти
            return users.FirstOrDefault(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase));
        }

        // Метод для получения задачи по ID
        public async Task<TasksLib?> GetTaskByIdAsync(int taskId)
        {
            return await _projectContext.Tasks
                .Include(t => t.Users)        // если нужно получить пользователей, связанных с задачей
                .Include(t => t.TaskProjects)     // если нужны связи с проектами
                .Include(t => t.Project)
                .Include(t => t.UserTasks)
                .FirstOrDefaultAsync(t => t.ID == taskId);
        }

        // Метод для добавления пользователя в задачу
        public async Task AddUserToTaskAsync(int userId, int taskId, string role)
        {
            // Проверка существования связи
            var existing = await _projectContext.UserTask
                .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TaskId == taskId);

            if (existing != null)
            {
                throw new InvalidOperationException("Пользователь уже добавлен в задачу.");
            }

            // Загрузка объектов User и Task
            var user = await _projectContext.Users.FirstOrDefaultAsync(u => u.ID == userId);
            var task = await _projectContext.Tasks.FirstOrDefaultAsync(t => t.ID == taskId);

            if (user == null || task == null)
            {
                throw new InvalidOperationException("Пользователь или задача не найдены.");
            }

            // Создание связи
            var userTask = new UserTask
            {
                UserId = userId,
                User = user,
                TaskId = taskId,
                Task = task,
                Role = role
            };

            _projectContext.UserTask.Add(userTask);
            await _projectContext.SaveChangesAsync();
        }

        // Метод добавления пользователя в проект
        public async Task AddUserToProjectAsync(int userId, int projectId, string role)
        {
            var user = await _projectContext.Users.FindAsync(userId);
            var project = await _projectContext.Projects.FindAsync(projectId);

            if (user == null || project == null)
                throw new ArgumentException("Пользователь или проект не найден.");

            var userProject = new UserProject
            {
                UserId = userId,
                ProjectId = projectId,
                Role = role,
                User = user,
                Project = project
            };

            _projectContext.UserProject.Add(userProject);
            await _projectContext.SaveChangesAsync();
        }

    }
}
