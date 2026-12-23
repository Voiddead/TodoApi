IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223111203_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(80) NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223111203_InitialCreate'
)
BEGIN
    CREATE TABLE [TodoLists] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(100) NOT NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_TodoLists] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TodoLists_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223111203_InitialCreate'
)
BEGIN
    CREATE TABLE [TodoItems] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(200) NOT NULL,
        [IsDone] bit NOT NULL,
        [TodoListId] int NOT NULL,
        CONSTRAINT [PK_TodoItems] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TodoItems_TodoLists_TodoListId] FOREIGN KEY ([TodoListId]) REFERENCES [TodoLists] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223111203_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] ON;
    EXEC(N'INSERT INTO [Users] ([Id], [Name])
    VALUES (1, N''Анна''),
    (2, N''Иван''),
    (3, N''Мария''),
    (4, N''Олег''),
    (5, N''Софья'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223111203_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Title', N'UserId') AND [object_id] = OBJECT_ID(N'[TodoLists]'))
        SET IDENTITY_INSERT [TodoLists] ON;
    EXEC(N'INSERT INTO [TodoLists] ([Id], [Title], [UserId])
    VALUES (1, N''Учёба'', 1),
    (2, N''Покупки'', 1),
    (3, N''Спорт'', 2),
    (4, N''Дом'', 3),
    (5, N''Поездка'', 4)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Title', N'UserId') AND [object_id] = OBJECT_ID(N'[TodoLists]'))
        SET IDENTITY_INSERT [TodoLists] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223111203_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsDone', N'Title', N'TodoListId') AND [object_id] = OBJECT_ID(N'[TodoItems]'))
        SET IDENTITY_INSERT [TodoItems] ON;
    EXEC(N'INSERT INTO [TodoItems] ([Id], [IsDone], [Title], [TodoListId])
    VALUES (1, CAST(1 AS bit), N''Выбрать тему API'', 1),
    (2, CAST(0 AS bit), N''Сдать практическую работу'', 1),
    (3, CAST(0 AS bit), N''Купить тетради'', 2),
    (4, CAST(1 AS bit), N''Пробежать 3 км'', 3),
    (5, CAST(0 AS bit), N''Полить цветы'', 4)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsDone', N'Title', N'TodoListId') AND [object_id] = OBJECT_ID(N'[TodoItems]'))
        SET IDENTITY_INSERT [TodoItems] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223111203_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TodoItems_TodoListId] ON [TodoItems] ([TodoListId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223111203_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TodoLists_UserId] ON [TodoLists] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223111203_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261223111203_InitialCreate', N'11.0.0');
END;

COMMIT;
GO

