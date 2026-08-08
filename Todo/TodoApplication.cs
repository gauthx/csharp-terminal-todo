using Spectre.Console;
using Todo.application;
using Todo.models;
using Todo.repositories;
using static System.Environment;
using Task = Todo.models.Task;


namespace Todo;

public class TodoApplication(ITodoStore todoStore)
{
   private void ManageTask(Todo.models.Todo todo,Task task)
   {
      var command = Utils.ShowMenu("Select an option", Menus.Task);

      switch (command)
      {
         case TaskCommands.ToggleStatus:
            todoStore.ToggleTaskStatus(todo.Id,task.Id);
            break;
         case TaskCommands.DeleteTask:
            todoStore.DeleteTask(todo.Id,task.Id);
            break;
         case TaskCommands.BackToPreviousMenu:
            break;
      }
   }

   private void ManageTasks(models.Todo todo)
   {
      var tasks = todo.ListTasks();
      if (!tasks.Any())
      {
         AnsiConsole.MarkupLine("[yellow]There are no tasks to manage.[/]");
      }
      var selectionPrompt = new SelectionPrompt<Task>().
         Title("Select task you want to manage:").
         AddChoices(tasks).
         UseConverter(task => task.ToString());
            
      var selectedTask = AnsiConsole.Prompt(selectionPrompt);
      ManageTask(todo,selectedTask);

   }

   private void ManageTodo(Todo.models.Todo todo)
   {
      var command = Utils.ShowMenu("Select an option:", Menus.Todo);
      switch (command)
      {
         case TodoCommands.AddTask:
            var taskTitle = AnsiConsole.Ask<string>("Enter task title:");
            todoStore.AddTask(todo.Id, taskTitle);
            break;
         case TodoCommands.ManageTasks:
            ManageTasks(todo);
            break;
         case TodoCommands.DeleteTodo:
            todoStore.DeleteTodo(todo.Id);
            break;
         case TodoCommands.BackToMainMenu:
            break;
      }
   }


   private void ManageTodos()
   {
      var todos = todoStore.ListTodos();
      if (todos.Count == 0)
      {
         AnsiConsole.MarkupLine("[yellow]There are no todos to manage.[/]");
         return;
      }
      var selectionPrompt = new SelectionPrompt<Todo.models.Todo>().
         Title("Select todo you want to manage:").
         AddChoices(todos).
         UseConverter(todo => todo.Title);
            
      var todo = AnsiConsole.Prompt(selectionPrompt);
      ManageTodo(todo);

   }
   public void Run()
   {
      while (true)
      {
         var command = Utils.ShowMenu("Select an option:", Menus.Main);
    
         switch (command)
         {
            case MainMenuCommands.AddTodo:
               var title = AnsiConsole.Ask<string>("Enter todo title:");
               todoStore.AddTodo(title);
               break;
            case MainMenuCommands.ManageToDos:
               ManageTodos();
               break;
            case MainMenuCommands.Exit:
               Exit(0);
               break;
         }    
      }
   }
}