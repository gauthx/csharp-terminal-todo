namespace Todo.models;

public enum MainMenuCommands
{
    AddTodo,
    ManageToDos,
    Exit
};

public enum TodoCommands
{
    AddTask,
    ManageTasks,
    DeleteTodo,
    BackToMainMenu
}

public enum TaskCommands
{
    ToggleStatus,
    DeleteTask,
    BackToPreviousMenu
}