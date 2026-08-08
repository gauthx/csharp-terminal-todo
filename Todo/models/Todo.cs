namespace Todo.models;

public class Todo(string id, string title)
{
    public string Title { get; } = title;
    public string Id { get; } = id;
    private readonly List<Task> _tasks = new();

    public void AddTask(string taskTitle)
    {
        _tasks.Add(new Task(Guid.NewGuid().ToString(),taskTitle));
    }
    
    public Task[] ListTasks()
    {
        return [.. _tasks];
    }

    public void ToggleTask(string taskId)
    {
        var task = _tasks.Find(task => task.Id == taskId);
        task?.ToggleDone();
    }

    public void DeleteTask(string taskId)
    {
         _tasks.RemoveAll(task => task.Id == taskId);
        
    }
}