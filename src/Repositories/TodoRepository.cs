namespace TodoListApp.src.Repositories;

using TodoListApp.src.Models;

public class TodoRepository {
  private readonly List<Todo> _todos = [
    new Todo("Leer", "Leer un buen libro antes de dormir."),
    new Todo("Jugar ajedrez", "Jugar ajedrez ejercita el cerebro."),
    new Todo("Programar", "Debo dedicarle tiempo a Python, JavaScript y C#."),
    new Todo("Descansar", "Descansar también es parte del negocio."),
  ];

  public List<Todo> GetAll() {
    return _todos;
  }
  public void Add(Todo todo) {
    _todos.Add(todo);
  }
  public int Remove(Guid uuid) {
    int removeItem = _todos.RemoveAll(t => t.Uuid == uuid);
    return removeItem;
  }
}