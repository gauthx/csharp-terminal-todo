using Todo.models;

namespace Todo.application;

public record MenuItem<TCommand>(string Title,TCommand Command);
public static class Menus
{
    public static readonly MenuItem<MainMenuCommands>[] Main =
    [
        new("Add a new todo", MainMenuCommands.AddTodo),
        new("Manage Todos", MainMenuCommands.ManageToDos),
        new("Exit", MainMenuCommands.Exit)
    ];

    public static readonly MenuItem<TodoCommands>[] Todo =
    [
        new("Add a new task", TodoCommands.AddTask),
        new("Manage Tasks", TodoCommands.ManageTasks),
        new("Delete todo", TodoCommands.DeleteTodo),
        new("Back to Main Menu", TodoCommands.BackToMainMenu)
    ];

    public static readonly MenuItem<TaskCommands>[] Task =
    [
        new("Toggle Task Status", TaskCommands.ToggleStatus),
        new("Delete Task", TaskCommands.DeleteTask),
        new("Back to Previous Menu", TaskCommands.BackToPreviousMenu)
    ];
}