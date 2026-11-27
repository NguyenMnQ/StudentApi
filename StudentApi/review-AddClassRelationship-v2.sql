BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Students]') AND [c].[name] = N'Name');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Students] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [Students] ALTER COLUMN [Name] nvarchar(100) NOT NULL;

CREATE TABLE [Classes] (
    [Id] int NOT NULL IDENTITY,
    [ClassName] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Classes] PRIMARY KEY ([Id])
);

ALTER TABLE [Students] ADD [ClassId] int NULL;


        DECLARE @DefaultClassId INT;

        INSERT INTO Classes (ClassName)
        VALUES (N'Chưa phân lớp');

        SET @DefaultClassId = CONVERT(INT, SCOPE_IDENTITY());

        --UPDATE Students
        --SET ClassId = @DefaultClassId
        --WHERE ClassId IS NULL;

        EXEC sys.sp_executesql
            N'UPDATE dbo.Students
              SET ClassId = @ClassId
              WHERE ClassId IS NULL;',
            N'@ClassId int',
            @ClassId = @DefaultClassId;


DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Students]') AND [c].[name] = N'ClassId');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Students] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [Students] ALTER COLUMN [ClassId] int NOT NULL;

CREATE INDEX [IX_Students_ClassId] ON [Students] ([ClassId]);

ALTER TABLE [Students] ADD CONSTRAINT [FK_Students_Classes_ClassId] FOREIGN KEY ([ClassId]) REFERENCES [Classes] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261023121520_AddClassRelationship', N'10.0.11');

COMMIT;
GO


USE StudentDb;

SELECT COUNT(*) AS TotalStudents
FROM dbo.Students;

SELECT
    s.Id,
    s.Name,
    s.Score,
    s.ClassId,
    c.ClassName
FROM dbo.Students AS s
LEFT JOIN dbo.Classes AS c ON s.ClassId = c.Id
ORDER BY s.Id;

SELECT MigrationId, ProductVersion
FROM dbo.__EFMigrationsHistory
ORDER BY MigrationId;

SELECT
    fk.name AS ForeignKeyName,
    fk.delete_referential_action_desc AS DeleteAction
FROM sys.foreign_keys AS fk
WHERE fk.name = N'FK_Students_Classes_ClassId';