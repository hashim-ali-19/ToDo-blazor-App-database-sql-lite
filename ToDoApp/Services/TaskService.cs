using ToDoApp.Data;
using ToDoApp.Models;

namespace ToDoApp.Services
{
    public class TaskService
    {
        private readonly AppDbContext _context;

        public List<TaskItem> Tasks { get; set; } = new();

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public void LoadTasks()
        {
            Tasks = _context.Tasks
                .OrderBy(t => t.Id)
                .ToList();
        }

        public void AddTask(string description)
        {
            var task = new TaskItem
            {
                TaskDescription = description,
                IsComplete = false
            };

            _context.Tasks.Add(task);
            _context.SaveChanges();

            LoadTasks();
        }

        public void RemoveTask(TaskItem task)
        {
            var dbTask = _context.Tasks.Find(task.Id);

            if (dbTask != null)
            {
                _context.Tasks.Remove(dbTask);
                _context.SaveChanges();
                LoadTasks();
            }
        }

        public void UpdateTask(TaskItem task)
        {
            var dbTask = _context.Tasks.Find(task.Id);

            if (dbTask != null)
            {
                dbTask.TaskDescription = task.TaskDescription;
                dbTask.IsComplete = task.IsComplete;

                _context.SaveChanges();
                LoadTasks();
            }
        }
    }
}