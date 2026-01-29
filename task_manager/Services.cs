using System.Text.Json;
namespace task_manager;

public class Services
{
    private List<ToDo> tasks;
    private const string FilePath = "tasks.json";

    public Services()
    {
        Load(); 
    }
    
    private void Load()
    {
        if (!File.Exists(FilePath))
        {
            tasks = new List<ToDo>();
            return;
        }


        string json = File.ReadAllText(FilePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            tasks = new List<ToDo>();
        }
        else
        {
            tasks = JsonSerializer.Deserialize<List<ToDo>>(json);
        }
    }
    
    private void Save()
    {
        string json = JsonSerializer.Serialize(tasks);
        File.WriteAllText(FilePath, json);
    }
    
    public void AddTask (string title)
    {
        int id;

        if (tasks.Count == 0)
        {
            id = 1;
        } else {
            id = tasks.Max(t => t.Id) + 1;
        }
        
        tasks.Add(new ToDo()
        {
            Id = id,
            Title = title,
            Completed = false
        });
        
        Save();
    }

    public List<ToDo> GetTasks()
    {
        return tasks;
    }

    public bool CompleteTask(int id)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return false;
        }
        
        task.Completed = true;
        Save();
        return true;
    }

    public bool DeleteTask(int id)
    {
        ToDo taskToDelete = null;
        
        foreach (ToDo task in tasks)
        {
            if (task.Id == id)
            {
                taskToDelete = task;
                break;
            }
        }

        if (taskToDelete == null)
        {
            return false;
        }
        
        tasks.Remove(taskToDelete);
        Save();
        return true;
    }
}
    