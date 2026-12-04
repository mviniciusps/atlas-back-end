USE [AtlasComex];
GO

IF COL_LENGTH('dbo.DocumentoProcesso', 'Identificacao') IS NULL
BEGIN
    ALTER TABLE dbo.DocumentoProcesso
    ADD Identificacao NVARCHAR(200) NULL;
END;
GO

IF COL_LENGTH('dbo.DocumentoProcesso', 'HabilitarAoParceiro') IS NULL
BEGIN
    ALTER TABLE dbo.DocumentoProcesso
    ADD HabilitarAoParceiro BIT NOT NULL
        CONSTRAINT DF_DocumentoProcesso_HabilitarAoParceiro
        DEFAULT (0);
END;
GO