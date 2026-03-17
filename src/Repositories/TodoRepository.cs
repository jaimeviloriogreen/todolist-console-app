namespace TodoListApp.src.Repositories;

using TodoListApp.src.Enums;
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

  public Todo GetOne(Guid uuid) {
    Todo todo = _todos.First(t => t.Uuid == uuid);
    return todo;
  }
  public Todo Update(Guid uuid, string name, string description, TodoEnum status) {
    Todo todo = GetOne(uuid);

    todo.Name = name;
    todo.Description = description;
    todo.Status = status;
    return todo;
  }
}