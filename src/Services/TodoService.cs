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
    double countComplete = allTodos.Count(t => t.Status == TodoEnum.Completado);
    double countPending = allTodos.Count(t => t.Status == TodoEnum.Pendiente);
    double countInProgress = allTodos.Count(t => t.Status == TodoEnum.EnProgreso);

    double avgComplete = (countTodos > 0 ? countComplete / countTodos : 0) * 100;
    double avgPending = (countTodos > 0 ? countPending / countTodos : 0) * 100;
    double avgInProgress = (countTodos > 0 ? countInProgress / countTodos : 0) * 100;

    return (avgComplete, avgInProgress, avgPending);
  }

  public bool Remove(Guid uuid) {
    int removed = _repository.Remove(uuid);
    return removed > 0;
  }
}