
namespace TodoListApp.src.Widgets;

public static class PanelWidget {
  public static void DrawPanel(string name, string description, string status) {
    var panel = new Panel(
            new Rows(
                new Markup($"[bold GreenYellow]Tarea:[/] {name}"),
                new Markup($"[bold GreenYellow]Descripción:[/] {description}"),
                new Markup($"[bold GreenYellow]Estatus:[/] {status}")
                )
              )
        .Header("[Yellow3_1]Resumen[/]")
        .Border(BoxBorder.Rounded)
        .Padding(1, 1);
    AnsiConsole.Write(panel);
  }
}