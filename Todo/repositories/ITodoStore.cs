using System.Collections.ObjectModel;

namespace Todo.repositories;

public interface ITodoStore
{
    void AddTodo(string title);

    ReadOnlyCollection<models.Todo> ListTodos();
    void AddTask(string todoId, string taskTitle);
    void ToggleTaskStatus(string todoId,string taskId);
    void DeleteTodo(string todoId);
    void DeleteTask(string todoId, string taskId);
}