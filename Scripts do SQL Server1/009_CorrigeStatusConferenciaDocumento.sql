USE [AtlasComex];
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.DocumentoProcesso', N'U') IS NULL
BEGIN
    ;THROW 50001, N'A tabela dbo.DocumentoProcesso não existe.', 1;
END;

IF COL_LENGTH(N'dbo.DocumentoProcesso', N'StatusConferencia') IS NULL
BEGIN
    ;THROW 50002, N'A coluna StatusConferencia não existe.', 1;
END;

IF EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.DocumentoProcesso')
      AND name = N'CK_DocumentoProcesso_StatusConferencia'
)
BEGIN
    ALTER TABLE dbo.DocumentoProcesso
        DROP CONSTRAINT CK_DocumentoProcesso_StatusConferencia;
END;

UPDATE dbo.DocumentoProcesso
SET StatusConferencia = N'Aguardando conferência'
WHERE StatusConferencia = N'Não conferido';

ALTER TABLE dbo.DocumentoProcesso WITH CHECK
ADD CONSTRAINT CK_DocumentoProcesso_StatusConferencia
CHECK (
    StatusConferencia IN (
        N'Aguardando conferência',
        N'Conferido',
        N'Com divergência'
    )
);

ALTER TABLE dbo.DocumentoProcesso
    CHECK CONSTRAINT CK_DocumentoProcesso_StatusConferencia;

COMMIT TRANSACTION;
GO
