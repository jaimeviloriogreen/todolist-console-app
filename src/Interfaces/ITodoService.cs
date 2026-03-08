using TodoListApp.src.Models;
namespace TodoListApp.src.Interfaces;

public interface ITodoService {
  // void Add(Student student);
  List<Todo> GetAll();
}