namespace Todo.models;

public class Task(string id, string taskTitle)
{
    public string Id { get; } = id;
    private bool _isDone = false;

    public override string ToString()
    {
        var taskStatusEmoji = _isDone ? "✅" : "❌";
        return taskTitle + " " +taskStatusEmoji;
    }

    public void ToggleDone()
    {
        _isDone = !_isDone;
    }
}