namespace TodoListApp.src.Widgets;

public static class SpinnerWidget {
  public static void ShowSpinner(string message, int sleepTime = 2000) {
    AnsiConsole.Status()
    .Start($"[yellow]{message}[/]", ctx => {
      // Simulate grinding
      Thread.Sleep(sleepTime);
    });

  }
}