namespace TodoApi;

public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<TodoList> Lists { get; } = [];
}

public class TodoList
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public List<TodoItem> Items { get; } = [];
}

public class TodoItem
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public bool IsDone { get; set; }
    public int TodoListId { get; set; }
    public TodoList TodoList { get; set; } = null!;
}
