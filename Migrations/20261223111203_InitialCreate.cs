using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoApi.Migrations;

/// <inheritdoc />
public partial class _20261223111203_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TodoLists",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                UserId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TodoLists", x => x.Id);
                table.ForeignKey(
                    name: "FK_TodoLists_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TodoItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                IsDone = table.Column<bool>(type: "bit", nullable: false),
                TodoListId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TodoItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_TodoItems_TodoLists_TodoListId",
                    column: x => x.TodoListId,
                    principalTable: "TodoLists",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Анна" },
                { 2, "Иван" },
                { 3, "Мария" },
                { 4, "Олег" },
                { 5, "Софья" }
            });

        migrationBuilder.InsertData(
            table: "TodoLists",
            columns: new[] { "Id", "Title", "UserId" },
            values: new object[,]
            {
                { 1, "Учёба", 1 },
                { 2, "Покупки", 1 },
                { 3, "Спорт", 2 },
                { 4, "Дом", 3 },
                { 5, "Поездка", 4 }
            });

        migrationBuilder.InsertData(
            table: "TodoItems",
            columns: new[] { "Id", "IsDone", "Title", "TodoListId" },
            values: new object[,]
            {
                { 1, true, "Выбрать тему API", 1 },
                { 2, false, "Сдать практическую работу", 1 },
                { 3, false, "Купить тетради", 2 },
                { 4, true, "Пробежать 3 км", 3 },
                { 5, false, "Полить цветы", 4 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_TodoItems_TodoListId",
            table: "TodoItems",
            column: "TodoListId");

        migrationBuilder.CreateIndex(
            name: "IX_TodoLists_UserId",
            table: "TodoLists",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TodoItems");

        migrationBuilder.DropTable(
            name: "TodoLists");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
