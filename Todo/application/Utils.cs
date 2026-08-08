using Spectre.Console;

namespace Todo.application;

public static class Utils
{
    public static TCommand ShowMenu<TCommand>(
        string title,
        IEnumerable<MenuItem<TCommand>> items)
    {
        return AnsiConsole.Prompt(
                new SelectionPrompt<MenuItem<TCommand>>()
                    .Title(title)
                    .AddChoices(items)
                    .UseConverter(x => x.Title))
            .Command; 
    }
}