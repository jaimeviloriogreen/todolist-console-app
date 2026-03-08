namespace TodoListApp.src.Widgets;

public static class StatusMsgWidget {
  private static void Render(string message, string color) {
    AnsiConsole.MarkupLine($"[{color}]{message}[/]");
  }
  public static void Success(string message) => Render(message, "SteelBlue1");
  public static void Error(string message) => Render(message, "red");
  public static void Warning(string message) => Render(message, "yellow");
  public static void Info(string message) => Render(message, "Cyan");
}