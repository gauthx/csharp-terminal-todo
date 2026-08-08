using Spectre.Console;
using Todo.application;
using Todo.models;
using Todo.repositories;
using static System.Environment;
using Task = Todo.models.Task;


namespace Todo;

public class TodoApplication(ITodoStore todoStore)
{ 
   void ManageTask(Todo.models.Todo todo,Task task)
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

   void ManageTodo(Todo.models.Todo todo)
   {
      Console.WriteLine("In Manage Todo");
      var command = Utils.ShowMenu("Select an option:", Menus.Todo);

      switch (command)
      {
         case TodoCommands.AddTask:
            var taskTitle = AnsiConsole.Ask<string>("Enter task title:");
            todoStore.AddTask(todo.Id, taskTitle);
            break;
         case TodoCommands.ManageTasks:
            var selectionPrompt = new SelectionPrompt<Task>().
               Title("Select task you want to manage:").
               AddChoices(todo.ListTasks()).
               UseConverter(task => task.ToString());
            
            var selectedTask = AnsiConsole.Prompt(selectionPrompt);
            ManageTask(todo,selectedTask);
            break;
         case TodoCommands.DeleteTodo:
            todoStore.DeleteTodo(todo.Id);
            break;
         case TodoCommands.BackToMainMenu:
            break;
      }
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
               var selectionPrompt = new SelectionPrompt<Todo.models.Todo>().
                  Title("Select todo you want to manage:").
                  AddChoices(todoStore.ListTodos()).
                  UseConverter(todo => todo.Title);
            
               var todo = AnsiConsole.Prompt(selectionPrompt);
               ManageTodo(todo);
               break;
            case MainMenuCommands.Exit:
               Exit(0);
               break;
         }    
      }
   }
}