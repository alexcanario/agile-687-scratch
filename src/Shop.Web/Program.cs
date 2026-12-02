using System.Reflection;
var app = WebApplication.CreateBuilder(args).Build();
var version = Assembly.GetExecutingAssembly().GetName().Version!.ToString(3);
app.MapGet("/", () => $"shop687 {version}");
app.Run();
