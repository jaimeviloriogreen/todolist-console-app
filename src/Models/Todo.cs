namespace TodoListApp.src.Models;

using TodoListApp.src.Enums;
using TodoListApp.src.Interfaces;

public class Todo(string name, string description) : ITodo {
  public Guid Uuid { get; } = Guid.NewGuid();
  public string Name { get; set; } = name;
  public string Description { get; set; } = description;
  public TodoEnum Status { get; set; } = TodoEnum.Pendiente;
}