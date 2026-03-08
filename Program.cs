global using Spectre.Console;
using TodoListApp.src.Repositories;

using TodoListApp.src.Services;
using TodoListApp.src.Screens;
class Program {
  public static void Main(string[] args) {
    TodoRepository todoRepository = new();
    TodoService todoService = new(todoRepository);
    TodoScreen todoScreen = new(todoService);

    MainScreen mainScreen = new(todoScreen);

    mainScreen.ToShowMenu();

  }
}


