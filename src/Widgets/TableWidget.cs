namespace TodoListApp.src.Widgets;

public class TableWidget {
  public static Table CreateTable(string[] columns, bool bordered = false) {
    Table table = bordered ? new Table().Border(TableBorder.Rounded) : new();

    Array.ForEach(columns, column => table.AddColumn(column));
    return table;
  }
}