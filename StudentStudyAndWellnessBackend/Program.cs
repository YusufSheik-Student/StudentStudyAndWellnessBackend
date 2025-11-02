using System;
using StudentStudyAndWellness.Helpers;
using StudentStudyAndWellness.Services;

class Program
{
    static void Main()
    {
        var dbHelper = new DatabaseHelper();
        dbHelper.TestConnection();

        var taskService = new TaskService(dbHelper.ConnectionString);
        var tasks = taskService.GetTasksByUser(1);

        Console.WriteLine("\nTasks for User 1:");
        foreach (var t in tasks)
        {
            Console.WriteLine($"- {t.Title} | Status: {t.Status} | Due: {t.DueDate}");
        }

        Console.ReadKey();
    }
}
