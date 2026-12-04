USE [AtlasComex];
GO

IF OBJECT_ID(N'dbo.Importador', N'U') IS NULL
BEGIN
    ;THROW 50010, N'A tabela dbo.Importador nao existe.', 1;
END;
GO

IF COL_LENGTH(N'dbo.Importador', N'NomeFantasia') IS NOT NULL
BEGIN
    DECLARE @sql nvarchar(max) = N'
        IF EXISTS (
            SELECT 1
            FROM dbo.Importador
            WHERE NomeFantasia IS NOT NULL
              AND LEN(LTRIM(RTRIM(NomeFantasia))) > 0
        )
        BEGIN
            ;THROW 50011, N''Exporte os nomes fantasia antes de remover a coluna.'', 1;
        END;

        ALTER TABLE dbo.Importador DROP COLUMN NomeFantasia;
    ';

    EXEC sys.sp_executesql @sql;
END;
GO
