SELECT 'Users' AS TableName, COUNT(*) AS RowCountTotal FROM Users
UNION ALL SELECT 'TodoLists', COUNT(*) FROM TodoLists
UNION ALL SELECT 'TodoItems', COUNT(*) FROM TodoItems;

SELECT u.Name, l.Title AS ListTitle, t.Title AS TaskTitle, t.IsDone
FROM Users u
LEFT JOIN TodoLists l ON l.UserId = u.Id
LEFT JOIN TodoItems t ON t.TodoListId = l.Id
ORDER BY u.Id, l.Id, t.Id;
