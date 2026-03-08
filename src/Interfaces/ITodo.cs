using TodoListApp.src.Enums;

namespace TodoListApp.src.Interfaces;

interface ITodo {
  public Guid Uuid { get; }
  public string Name { get; set; }
  public string Description { get; set; }
  public TodoEnum Status { get; set; }
}