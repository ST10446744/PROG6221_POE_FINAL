using System.Collections.Generic;

namespace CyberSecurityAwarenessBot
{
    public class TaskManager
    {
        private DatabaseManager database =
            new DatabaseManager();

        private List<string> tasks;

        public TaskManager()
        {
            tasks = database.LoadTasks();
        }

        public void AddTask(string taskTitle)
        {
            database.AddTask(taskTitle);

            tasks = database.LoadTasks();
        }

        public string ShowTasks()
        {
            tasks = database.LoadTasks();

            if (tasks.Count == 0)
            {
                return "No tasks found.";
            }

            string result = "";

            for (int i = 0; i < tasks.Count; i++)
            {
                result +=
                    (i + 1) +
                    ". " +
                    tasks[i] +
                    "\n";
            }

            return result;
        }

        public string DeleteTask(int taskNumber)
        {
            tasks = database.LoadTasks();

            if (taskNumber <= 0 ||
                taskNumber > tasks.Count)
            {
                return "Invalid task number.";
            }

            database.DeleteTask(taskNumber);

            tasks = database.LoadTasks();

            return "Task deleted successfully.";
        }

        public string CompleteTask(int taskNumber)
        {
            tasks = database.LoadTasks();

            if (taskNumber <= 0 ||
                taskNumber > tasks.Count)
            {
                return "Invalid task number.";
            }

            database.CompleteTask(taskNumber);

            tasks = database.LoadTasks();

            return "Task marked as completed.";
        }
    }
}