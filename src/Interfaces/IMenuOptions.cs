namespace TodoListApp.src.interfaces;

public interface IMenuChoice {
  string Text { get; }
  int Option { get; }
}

public record MenuChoice(string Text, int Option) : IMenuChoice;