using TodoListApp.src.Prompts;
using TodoListApp.src.Widgets;
namespace TodoListApp.src.Screens;

public class MainScreen(TodoScreen todoScreen) {
  private readonly TodoScreen _todoScreen = todoScreen;
  private bool running = true;
  private readonly (string Text, int Option)[] choices = [
    ("1. Agregar una tarea", 1),
    ("2. Mostrar todas las tareas", 2),
    ("3. Eliminar una tarea", 3),
    ("4. Actualizar una tarea", 4),
    ("5. Mostrar estadística", 5),
    ("6. Salir del programa", 0)
  ];

  public void ToShowMenu() {

    while (running) {

      var selection = UserPrompt.Selection("Todo List App", choices, c => $"{c.Text}");
      var choice = UserPrompt.Prompt(selection);

      switch (choice.Option) {
        case 1:
          AnsiConsole.Clear();
          _todoScreen.AddTodo();
          break;
        case 2:
          AnsiConsole.Clear();
          _todoScreen.ShowAllTodo();
          break;
        case 3:
          AnsiConsole.Clear();
          _todoScreen.DeleteTodo();
          break;
        case 4:
          AnsiConsole.Clear();
          _todoScreen.UpdateTodo();
          break;
        case 5:
          AnsiConsole.Clear();
          _todoScreen.ShowTodoStats();
          break;
        case 0:
          AnsiConsole.Clear();
          ToConfirmExit();
          break;
      }
    }
  }

  private void ToConfirmExit() {

    bool confirmed = UserPrompt.Confirm("¿Estás seguro que deseas salir?");

    if (confirmed) {
      AnsiConsole.Clear();
      StatusMsgWidget.Info("Sesión finalizada correctamente.");
      running = false;
    }
    else {
      AnsiConsole.Clear();
    }
  }
}