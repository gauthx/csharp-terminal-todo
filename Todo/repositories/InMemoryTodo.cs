using System.Collections.ObjectModel;

namespace Todo.repositories;

public class InMemoryTodo : ITodoStore
{
    private readonly List<models.Todo> _todos = [];

    public void AddTodo(string title)
    {
        _todos.Add(new models.Todo(Guid.NewGuid().ToString(),title));
    }

    public ReadOnlyCollection<models.Todo> ListTodos()
    {
        return _todos.ToList().AsReadOnly();
    }

    public void AddTask(string todoId, string taskTitle)
    {
        var todo = _todos.Find(to => to.Id == todoId);
        todo?.AddTask(taskTitle);
    }

    public void ToggleTaskStatus(string todoId, string taskId)
    {
        var todo = _todos.Find(to => to.Id == todoId);
        todo?.ToggleTask(taskId);
    }

    public void DeleteTodo(string todoId)
    {
        _todos.RemoveAll(t => t.Id == todoId);
    }

    public void DeleteTask(string todoId, string taskId)
    {
        var todo = _todos.Find(to => to.Id == todoId);
        todo?.DeleteTask(taskId);
    }
}