using System.Data;
using TodoListApp.src.Enums;
using TodoListApp.src.Interfaces;
using TodoListApp.src.Models;
using TodoListApp.src.Repositories;

namespace TodoListApp.src.Services;

public class TodoService(TodoRepository repository) : ITodoService {
  private readonly TodoRepository _repository = repository;

  public List<Todo> GetAll() {
    return _repository.GetAll();
  }
  public void Add(string name, string description) {
    Todo todo = new(name, description);
    _repository.Add(todo);
  }

  public (double, double, double) Stats() {
    var allTodos = GetAll();

    double countTodos = allTodos.Count;
    double countComplete = allTodos.Count(t => t.Status == TodoEnum.Completada);
    double countPending = allTodos.Count(t => t.Status == TodoEnum.Pendiente);
    double countActive = allTodos.Count(t => t.Status == TodoEnum.Activa);

    double avgComplete = (countTodos > 0 ? countComplete / countTodos : 0) * 100;
    double avgPending = (countTodos > 0 ? countPending / countTodos : 0) * 100;
    double avgActive = (countTodos > 0 ? countActive / countTodos : 0) * 100;

    return (avgComplete, avgActive, avgPending);
  }

  public bool Remove(Guid uuid) {
    int removed = _repository.Remove(uuid);
    return removed > 0;
  }

  public Todo GetOne(Guid uuid) {
    Todo todo = _repository.GetOne(uuid);
    return todo;
  }

  public bool Update(Guid uuid, string name, string descripción, string status) {

    TodoEnum todoEnum = status switch {
      "Completada" => TodoEnum.Completada,
      "Pendiente" => TodoEnum.Pendiente,
      "Activa" => TodoEnum.Activa,
      _ => TodoEnum.Pendiente
    };


    Todo updated = _repository.Update(uuid, name, descripción, todoEnum);
    return updated != null;
  }
}