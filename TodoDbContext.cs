using Microsoft.EntityFrameworkCore;

namespace TodoApi;

public class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<TodoList> TodoLists => Set<TodoList>();
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<User>().Property(x => x.Name).HasMaxLength(80).IsRequired();
        model.Entity<TodoList>().Property(x => x.Title).HasMaxLength(100).IsRequired();
        model.Entity<TodoItem>().Property(x => x.Title).HasMaxLength(200).IsRequired();

        model.Entity<TodoList>().HasOne(x => x.User).WithMany(x => x.Lists)
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<TodoItem>().HasOne(x => x.TodoList).WithMany(x => x.Items)
            .HasForeignKey(x => x.TodoListId).OnDelete(DeleteBehavior.Cascade);

        model.Entity<User>().HasData(
            new User { Id = 1, Name = "Анна" },
            new User { Id = 2, Name = "Иван" },
            new User { Id = 3, Name = "Мария" },
            new User { Id = 4, Name = "Олег" },
            new User { Id = 5, Name = "Софья" });

        model.Entity<TodoList>().HasData(
            new TodoList { Id = 1, UserId = 1, Title = "Учёба" },
            new TodoList { Id = 2, UserId = 1, Title = "Покупки" },
            new TodoList { Id = 3, UserId = 2, Title = "Спорт" },
            new TodoList { Id = 4, UserId = 3, Title = "Дом" },
            new TodoList { Id = 5, UserId = 4, Title = "Поездка" });

        model.Entity<TodoItem>().HasData(
            new TodoItem { Id = 1, TodoListId = 1, Title = "Выбрать тему API", IsDone = true },
            new TodoItem { Id = 2, TodoListId = 1, Title = "Сдать практическую работу" },
            new TodoItem { Id = 3, TodoListId = 2, Title = "Купить тетради" },
            new TodoItem { Id = 4, TodoListId = 3, Title = "Пробежать 3 км", IsDone = true },
            new TodoItem { Id = 5, TodoListId = 4, Title = "Полить цветы" });
    }
}
