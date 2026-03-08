namespace TodoListApp.src.Widgets;

class ChartWidget {
  public static void DrawChart(string title, List<(string Status, double Porcentaje, Color Color)> values) {
    var chart = new BarChart()
    .Label($"[green]{title}[/]")
    .WithMaxValue(100)
    .AddItems(values.Select(v => new BarChartItem(v.Status, double.Parse($"{v.Porcentaje:N2}"), v.Color)));

    AnsiConsole.Write(chart);
  }
}