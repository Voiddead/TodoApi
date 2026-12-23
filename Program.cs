using Microsoft.EntityFrameworkCore;
using TodoApi;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("TodoDb")
    ?? throw new InvalidOperationException("Не задана строка подключения TodoDb.");
builder.Services.AddDbContext<TodoDbContext>(options => options.UseSqlServer(connection));
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    await db.Database.MigrateAsync();
}

app.MapGet("/", async (TodoDbContext db) => new
{
    Database = db.Database.GetDbConnection().Database,
    Migrations = await db.Database.GetAppliedMigrationsAsync(),
    Users = await db.Users.CountAsync(),
    Lists = await db.TodoLists.CountAsync(),
    Tasks = await db.TodoItems.CountAsync(),
    Routes = new[] { "/api/users", "/api/lists", "/api/tasks" }
});
app.MapGet("/api/users", (TodoDbContext db) => db.Users.OrderBy(u => u.Id)
    .Select(u => new { u.Id, u.Name, ListCount = u.Lists.Count }).ToListAsync());
app.MapGet("/api/lists", (TodoDbContext db) => db.TodoLists.OrderBy(l => l.Id)
    .Select(l => new { l.Id, l.Title, l.UserId, Owner = l.User.Name, TaskCount = l.Items.Count })
    .ToListAsync());
app.MapGet("/api/tasks", (TodoDbContext db, int? listId, bool? isDone) =>
{
    var tasks = db.TodoItems.AsQueryable();
    if (listId.HasValue) tasks = tasks.Where(t => t.TodoListId == listId.Value);
    if (isDone.HasValue) tasks = tasks.Where(t => t.IsDone == isDone.Value);
    return tasks.OrderBy(t => t.Id)
        .Select(t => new { t.Id, t.Title, t.IsDone, t.TodoListId, ListTitle = t.TodoList.Title })
        .ToListAsync();
});
app.Run();
