using TodoListApp.src.Models;
using TodoListApp.src.Services;
using TodoListApp.src.Widgets;
using TodoListApp.src.Prompts;

namespace TodoListApp.src.Screens;

public class TodoScreen(TodoService todoService) {
  private readonly TodoService _todoService = todoService;
  private readonly string[] tableColumns = [
    "[GreenYellow]ID[/]",
    "[GreenYellow]Tarea[/]",
    "[GreenYellow]Descripción[/]",
    "[GreenYellow]Status[/]"
  ];
  public void ShowAllTodo() {
    List<Todo> todos = _todoService.GetAll();

    Table table = TableWidget.CreateTable(tableColumns);

    foreach (Todo todo in todos) {
      string status = todo.Status.ToString().Replace("EnProgreso", "En progreso");
      table.AddRow($"{todo.Uuid}"[..8], $"{todo.Name}", $"{todo.Description}", $"{status}");
    }

    AnsiConsole.Write(table);
    ToHandlePauseAndContinue();
  }
  public void AddTodo() {
    // TODO: Vaidate -> https://spectreconsole.net/console/prompts/text-prompt#rich-validation

    string name = UserPrompt.Ask("Ingresa una tarea:");
    string description = UserPrompt.Ask("Ingresa una descripción:");

    ToShowPanel(name, description);

    bool confirm = UserPrompt.Confirm("¿Desea continuar?");

    if (confirm) _todoService.Add(name, description);

    ToShowConfirmationMsg(confirm, "¡Tarea agregada!");

  }
  public void DeleteTodo() {
    // TODO: Verificar si puedo hacer este campo de la clase
    List<Todo> todos = _todoService.GetAll();

    var selection = ToShowSelectionOfTodos(todos);

    var choice = AnsiConsole.Prompt(selection);

    bool confirm = UserPrompt.Confirm("¿Desea continuar?");

    if (confirm) _todoService.Remove(choice.Uuid);

    ToShowConfirmationMsg(confirm, "¡Tarea eliminada!");

  }
  public void ShowTodoStats() {
    (double CompleteCount, double InProgressCount, double PendingCount) = _todoService.Stats();

    List<(string, double, Color)> values = [
      ("Completado", CompleteCount,  Color.Blue),
      ("Pendiente", PendingCount, Color.Red),
      ("En curso", InProgressCount, Color.Yellow)
    ];

    ToDrawChart("Estadísticas de progreso", values);
    ToHandlePauseAndContinue();
  }
  static private SelectionPrompt<Todo> ToShowSelectionOfTodos(List<Todo> todos) {
    var selection = UserPrompt.Selection(
      title: "Selecciona una tarea",
      choices: todos,
      todo => $"[GreenYellow]{todo.Name}:[/] {todo.Description}",
      enableSearch: true,
      pageSize: 10,
      placeholderText: "Escribe para buscar una tarea..."
    );

    return selection;
  }
  static private void ToShowConfirmationMsg(bool confirm, string succesMsg, string failMsg = "¡Operación cancelada!") {
    if (confirm) {
      Console.Clear();
      SpinnerWidget.ShowSpinner("Procesando información...");
      StatusMsgWidget.Success(succesMsg);
      Console.WriteLine();
    }
    else {
      Console.Clear();
      StatusMsgWidget.Info(failMsg);
      Console.WriteLine();
    }
  }
  static private void ToShowPanel(string name, string description) {
    AnsiConsole.WriteLine();
    PanelWidget.DrawPanel(name, description);
    AnsiConsole.WriteLine();
  }
  static private void ToDrawChart(string title, List<(string, double, Color)> values) {
    AnsiConsole.WriteLine();
    ChartWidget.DrawChart(title, values);
    AnsiConsole.WriteLine();
  }
  static private void ToHandlePauseAndContinue() {
    AnsiConsole.Markup("[GreenYellow]Presione cualquier tecla para continuar...[/]");
    Console.ReadKey(true); // espera cualquier tecla
    AnsiConsole.Clear();
  }
}