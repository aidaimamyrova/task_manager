namespace task_manager;

public class Services
{
    private List<ToDo> tasks;

    public void AddTask (string title)
    {
        int id;

        if (tasks.Count == 0)
        {
            id = 1;
        }
        else
        {
            id = tasks.Max(t => t.Id) + 1;
        }
        
        tasks.Add(new ToDo()
        {
            Id = id,
            Title = title,
            Completed = false
        });
    }

    public List<ToDo> GetTasks()
    {
        return tasks;
    }

    public bool CompleteTask(int id)
    {
        foreach (ToDo task in tasks)
        {
            tasks[id].Completed = true;
            return true;
        }
        return false;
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
        return true;
    }
}
    