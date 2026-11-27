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

        UPDATE Students
        SET ClassId = @DefaultClassId
        WHERE ClassId IS NULL;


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