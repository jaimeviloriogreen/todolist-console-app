namespace TodoListApp.src.Prompts;

public static class UserPrompt {
  public static bool Confirm(string message) {
    bool confirm = AnsiConsole.Confirm(message);
    return confirm;
  }
  public static SelectionPrompt<T> Selection<T>(
    string title,
    IEnumerable<T> choices,
    Func<T, string>? converter = null,
    bool wrapAround = true,
    bool enableSearch = false,
    string placeholderText = "",
    int pageSize = default
  ) where T : notnull {

    SelectionPrompt<T> prompt = new SelectionPrompt<T>()
    .Title(title)
    .AddChoices(choices)
    .HighlightStyle(new Style(Color.Green))
    .UseConverter(converter);

    if (wrapAround) prompt.WrapAround();
    if (enableSearch) prompt.EnableSearch().SearchPlaceholderText(placeholderText);
    if (pageSize > 0) prompt.PageSize(pageSize);

    return prompt;
  }
  public static T Ask<T>(T message, T? defaultValue = default) {
    string msgWithColor = $"[green]{message}[/]";

    T response = defaultValue == null ? AnsiConsole.Ask<T>(msgWithColor) : AnsiConsole.Ask<T>(msgWithColor, defaultValue);
    return response;
  }

  public static T Prompt<T>(IPrompt<T> prompt) {
    return AnsiConsole.Prompt<T>(prompt);
  }
}

