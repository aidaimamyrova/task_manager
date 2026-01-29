using System;

namespace task_manager;

public class Ui
{
    private Services service;
    
    public Ui(Services service)
    {
        this.service = service;
    }

    public void Start()
    {
        while (true)
        {
            Console.WriteLine("Task Manager");
            Console.WriteLine("1. Add a task");
            Console.WriteLine("2. View all tasks");
            Console.WriteLine("3. Mark task as completed");
            Console.WriteLine("4. Delete task");
            Console.WriteLine("5. Exit");
            
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    AddTask();
                    break;
                case "2":
                    GetTasks();
                    break;
                case "3":
                    CompleteTask();
                    break;
                case "4":
                    DeleteTask();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid input");
                    break;
            }
        }
    }
    private void AddTask()
    {
        Console.Write("Task title: ");
        string title = Console.ReadLine();


        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Title cannot be empty");
            return;
        }
        service.AddTask(title);
    }

    private void GetTasks()
    {
        List<ToDo> tasks = service.GetTasks();

        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks found");
            return;
        }

        foreach (ToDo task in tasks)
        {
            string status;

            if (task.Completed)
            {
                status = "Completed";
            }
            else
            {
                status = "Not completed";
            }
            Console.WriteLine(task.Id + ". [" + status + "] " + task.Title);
        }
    }

    private void CompleteTask()
    {
        Console.Write("Task ID: ");
        string title = Console.ReadLine();

        int id;
        if (int.TryParse(title, out id))
        {
            bool success = service.CompleteTask(id);
            if (!success)
            {
                Console.WriteLine("Task was not found");
            }
            else
            {
                Console.WriteLine("Task was successfully completed");
            }
        }
    }

    private void DeleteTask()
    {
        Console.Write("Task ID: ");
        string input = Console.ReadLine();

        int id;
        if (int.TryParse(input, out id))
        {
            bool success = service.DeleteTask(id);
            
            if (success)
            {
                Console.WriteLine("Task successfully deleted");
            }
            else {
                Console.WriteLine("Task was not found");
            }
        }
        else 
        {
            Console.WriteLine("Invalid input. Please try again");
        }
    }
}