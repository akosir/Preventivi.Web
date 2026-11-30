-- Decisioni 397-401: importazione di nuovi materiali, senza aggiornamenti.
-- Lo script non seleziona il database e non inserisce anagrafiche di prova.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @Versione INT=2026112801;
    DECLARE @Codice NVARCHAR(50)=N'PFW-IMPORT-MATERIALI';
    DECLARE @Script NVARCHAR(260)=N'PFW_05_Importazione_Materiali.sql';
    -- SHA-256 del payload fra i marcatori: righe LF, Trim, UTF-8.
    DECLARE @Impronta CHAR(64)='CA899A5F47FCC9AAF5AE6AE21C3F3F0F45D7963A9F08A48D336F3AF772D1700B';
    IF OBJECT_ID(N'dbo.VersioniSchema',N'U') IS NULL
        THROW 54810,'Registro VersioniSchema assente.',1;
    IF NOT EXISTS(SELECT 1 FROM dbo.VersioniSchema WITH(UPDLOCK,HOLDLOCK)
        WHERE Versione=2026112701 AND CodiceIntervento=N'PFW-IMPORT-DISTINTE-TRIGGER')
        THROW 54810,'Prerequisito 2026112701 non installato.',1;
    IF EXISTS(SELECT 1 FROM dbo.VersioniSchema WHERE Versione>@Versione)
        THROW 54810,'Il database contiene una versione successiva.',1;
    IF EXISTS(SELECT 1 FROM dbo.VersioniSchema WHERE Versione=@Versione AND CodiceIntervento=@Codice AND NomeScript=@Script AND ImprontaSha256=@Impronta)
    BEGIN COMMIT TRANSACTION; RETURN; END;
    IF EXISTS(SELECT 1 FROM dbo.VersioniSchema WHERE Versione=@Versione OR CodiceIntervento=@Codice OR NomeScript=@Script)
        THROW 54810,'Versione registrata con metadati differenti.',1;
/* PAYLOAD PFW-IMPORT-MATERIALI START */
IF OBJECT_ID(N'dbo.MaterialiImportazioni',N'U') IS NOT NULL
        THROW 54810,'La tabella MaterialiImportazioni esiste senza la versione attesa.',1;
    CREATE TABLE dbo.MaterialiImportazioni(
        IdImportazione UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_MaterialiImportazioni PRIMARY KEY,
        NomeFile NVARCHAR(260) NOT NULL,ImprontaSha256 CHAR(64) NOT NULL,Utente NVARCHAR(256) NOT NULL,
        DataOperazione DATETIME2(0) NOT NULL,Stato NVARCHAR(12) NOT NULL,
        NumeroMateriali INT NOT NULL,Messaggio NVARCHAR(2048) NOT NULL,
        CONSTRAINT CK_MaterialiImportazioni_Stato CHECK(Stato IN(N'Completata',N'Rifiutata')),
        CONSTRAINT CK_MaterialiImportazioni_Numero CHECK(
            (Stato=N'Completata' AND NumeroMateriali>0) OR (Stato=N'Rifiutata' AND NumeroMateriali=0)));
    CREATE UNIQUE INDEX UX_MaterialiImportazioni_FileCompletato
        ON dbo.MaterialiImportazioni(ImprontaSha256) WHERE Stato=N'Completata';
    DECLARE @CollationMateriali SYSNAME=(SELECT collation_name FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.Materiali') AND name=N'CodiceMateriale');
    DECLARE @CollationUM SYSNAME=(SELECT collation_name FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.UnitaMisura') AND name=N'CodiceUM');
    DECLARE @CollationFornitori SYSNAME=(SELECT collation_name FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.Fornitori') AND name=N'CodiceFornitore');
    IF @CollationMateriali IS NULL OR @CollationUM IS NULL OR @CollationFornitori IS NULL
        OR NOT EXISTS(SELECT 1 FROM sys.fn_helpcollations() WHERE name=@CollationMateriali)
        OR NOT EXISTS(SELECT 1 FROM sys.fn_helpcollations() WHERE name=@CollationUM)
        OR NOT EXISTS(SELECT 1 FROM sys.fn_helpcollations() WHERE name=@CollationFornitori)
        THROW 54810,'Colonne codice materiale/UM/fornitore non disponibili.',1;
    DECLARE @Definizione NVARCHAR(MAX);
    SET @Definizione=N'CREATE OR ALTER PROCEDURE dbo.Anagrafiche_Materiali_Importazione_Valida
    @Righe NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    IF ISNULL(ISJSON(@Righe),0) <> 1 OR LEFT(LTRIM(@Righe),1) <> N''[''
        THROW 54801, ''Formato del contenuto materiali non valido.'', 1;
    IF EXISTS(SELECT 1 FROM OPENJSON(@Righe) WHERE type <> 5)
        THROW 54801, ''Ogni riga deve contenere i dati di un materiale.'', 1;
    DECLARE @Dati TABLE(RigaExcel INT, Codice NVARCHAR(MAX), Descrizione NVARCHAR(MAX),
        Tipo NVARCHAR(MAX), UM NVARCHAR(MAX), Costo NVARCHAR(MAX), Acquisto NVARCHAR(MAX), Fornitore NVARCHAR(MAX), Note NVARCHAR(MAX));
    INSERT @Dati
    SELECT TRY_CONVERT(INT,RigaExcel),LTRIM(RTRIM(Codice)),LTRIM(RTRIM(Descrizione)),
        LTRIM(RTRIM(Tipo)),LTRIM(RTRIM(UM)),Costo,Acquisto,NULLIF(LTRIM(RTRIM(Fornitore)),N''''),Note
    FROM OPENJSON(@Righe) WITH(RigaExcel NVARCHAR(MAX),Codice NVARCHAR(MAX) ''$.CodiceMateriale'',
        Descrizione NVARCHAR(MAX),Tipo NVARCHAR(MAX) ''$.TipoMateriale'',UM NVARCHAR(MAX) ''$.CodiceUM'',
        Costo NVARCHAR(MAX) ''$.CostoUnitario'',Acquisto NVARCHAR(MAX) ''$.GestitoAAcquisto'',
        Fornitore NVARCHAR(MAX) ''$.CodiceFornitore'',Note NVARCHAR(MAX));
    DECLARE @Errori TABLE(RigaExcel INT, Campo NVARCHAR(100), Messaggio NVARCHAR(2048));
    IF NOT EXISTS(SELECT 1 FROM @Dati) INSERT @Errori VALUES(0,N''Righe'',N''Inserire almeno un materiale.'');
    INSERT @Errori SELECT ISNULL(RigaExcel,0),N''Riga'',N''Numero riga Excel non valido.''
        FROM @Dati WHERE RigaExcel IS NULL OR RigaExcel < 2 OR RigaExcel > 1048576;
    INSERT @Errori SELECT RigaExcel,N''Riga'',N''Numero riga duplicato nel file.''
        FROM @Dati GROUP BY RigaExcel HAVING COUNT(*) > 1;
    INSERT @Errori SELECT RigaExcel,N''Codice'',N''Codice obbligatorio, massimo 50 caratteri.''
        FROM @Dati WHERE NULLIF(Codice,N'''') IS NULL OR DATALENGTH(Codice) > 100;
    INSERT @Errori SELECT RigaExcel,N''Descrizione'',N''Descrizione obbligatoria, massimo 200 caratteri.''
        FROM @Dati WHERE NULLIF(Descrizione,N'''') IS NULL OR DATALENGTH(Descrizione) > 400;
    INSERT @Errori SELECT RigaExcel,N''Tipo materiale'',N''Selezionare un tipo materiale valido.''
        FROM @Dati WHERE Tipo IS NULL OR Tipo COLLATE Latin1_General_100_BIN2 NOT IN(N''MateriaPrima'',N''Accessorio'',N''Semilavorato'');
    INSERT @Errori SELECT RigaExcel,N''UM'',N''UM obbligatoria, massimo 10 caratteri.''
        FROM @Dati WHERE NULLIF(UM,N'''') IS NULL OR DATALENGTH(UM) > 20;
    INSERT @Errori SELECT RigaExcel,N''Fornitore'',N''Massimo 30 caratteri.''
        FROM @Dati WHERE DATALENGTH(Fornitore) > 60;
    INSERT @Errori SELECT RigaExcel,N''Note'',N''Massimo 500 caratteri.''
        FROM @Dati WHERE DATALENGTH(Note) > 1000;
    INSERT @Errori SELECT RigaExcel,N''Costo unitario'',N''Costo non negativo, massimo 14 cifre intere e 4 decimali, senza arrotondamenti.''
        FROM @Dati WHERE TRY_CONVERT(DECIMAL(38,18),Costo) IS NULL
        OR TRY_CONVERT(DECIMAL(18,4),Costo) IS NULL OR TRY_CONVERT(DECIMAL(38,18),Costo) < 0
        OR Costo COLLATE Latin1_General_100_BIN2 LIKE N''%[^0-9.]%''
        OR LEN(Costo)-LEN(REPLACE(Costo,N''.'',N'''')) > 1
        OR (CHARINDEX(N''.'',Costo) > 0 AND SUBSTRING(Costo,CHARINDEX(N''.'',Costo)+5,LEN(Costo)) COLLATE Latin1_General_100_BIN2 LIKE N''%[^0]%'')
        OR TRY_CONVERT(DECIMAL(38,18),Costo) <> TRY_CONVERT(DECIMAL(18,4),Costo);
    INSERT @Errori SELECT RigaExcel,N''Gestione acquisto'',N''Selezionare Si oppure No.''
        FROM @Dati WHERE Acquisto IS NULL OR Acquisto COLLATE Latin1_General_100_BIN2 NOT IN(N''true'',N''false'');
    INSERT @Errori SELECT RigaExcel,N''Fornitore'',N''Il fornitore e ammesso solo con gestione acquisto Si.''
        FROM @Dati WHERE Fornitore IS NOT NULL AND Acquisto <> N''true'';
    INSERT @Errori SELECT RigaExcel,N''Codice'',N''Codice duplicato nel file.''
        FROM (SELECT RigaExcel,Codice,COUNT(*) OVER(PARTITION BY Codice COLLATE __MATERIALI_COLLATION__) AS Numero FROM @Dati) AS d
        WHERE d.Numero > 1 AND NULLIF(d.Codice,N'''') IS NOT NULL;
    INSERT @Errori SELECT d.RigaExcel,N''Codice'',N''Codice gia presente, anche se non attivo. Nessun aggiornamento automatico.''
        FROM @Dati AS d WHERE EXISTS(SELECT 1 FROM dbo.Materiali WITH(UPDLOCK,HOLDLOCK)
            WHERE CodiceMateriale = d.Codice COLLATE __MATERIALI_COLLATION__);
    INSERT @Errori SELECT d.RigaExcel,N''UM'',N''Unita di misura inesistente o non attiva.''
        FROM @Dati AS d WHERE NOT EXISTS(SELECT 1 FROM dbo.UnitaMisura WITH(UPDLOCK,HOLDLOCK)
            WHERE CodiceUM = d.UM COLLATE __UM_COLLATION__ AND Attivo = 1);
    INSERT @Errori SELECT d.RigaExcel,N''Fornitore'',N''Fornitore inesistente o non attivo.''
        FROM @Dati AS d WHERE d.Fornitore IS NOT NULL AND NOT EXISTS(SELECT 1 FROM dbo.Fornitori WITH(UPDLOCK,HOLDLOCK)
            WHERE CodiceFornitore = d.Fornitore COLLATE __FORNITORI_COLLATION__ AND Attivo = 1);
    SELECT ISNULL(RigaExcel,0) AS RigaExcel,Campo,Messaggio FROM @Errori ORDER BY RigaExcel,Campo;
END;';
    SET @Definizione=REPLACE(REPLACE(REPLACE(@Definizione,N'__MATERIALI_COLLATION__',@CollationMateriali),N'__UM_COLLATION__',@CollationUM),N'__FORNITORI_COLLATION__',@CollationFornitori);
    EXEC sys.sp_executesql @Definizione;
    SET @Definizione=N'CREATE OR ALTER PROCEDURE dbo.Anagrafiche_Materiali_Importazione_Applica
    @IdImportazione UNIQUEIDENTIFIER,@NomeFile NVARCHAR(260),@ImprontaSha256 CHAR(64),
    @Utente NVARCHAR(256),@Righe NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @@TRANCOUNT <> 0 THROW 54801,''Avviare l''''importazione senza una transazione esterna.'',1;
    SET @NomeFile = NULLIF(LTRIM(RTRIM(@NomeFile)),N'''');
    SET @Utente = NULLIF(LTRIM(RTRIM(@Utente)),N'''');
    SET @ImprontaSha256 = UPPER(@ImprontaSha256);
    IF @IdImportazione IS NULL OR @NomeFile IS NULL OR @Utente IS NULL
       OR LOWER(RIGHT(@NomeFile,5)) <> N''.xlsx'' OR @ImprontaSha256 IS NULL
       OR LEN(@ImprontaSha256) <> 64 OR @ImprontaSha256 LIKE ''%[^0-9A-F]%''
        THROW 54801,''Metadati importazione non validi.'',1;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Blocco INT;
        EXEC @Blocco = sys.sp_getapplock @Resource=N''PFW-Importazione-Materiali'',
            @LockMode=N''Exclusive'',@LockOwner=N''Transaction'',@LockTimeout=10000;
        IF @Blocco < 0 THROW 54802,''Importazione in corso. Riprovare dopo una nuova anteprima.'',1;
        IF EXISTS(SELECT 1 FROM dbo.MaterialiImportazioni WITH(UPDLOCK,HOLDLOCK)
            WHERE IdImportazione=@IdImportazione OR (ImprontaSha256=@ImprontaSha256 AND Stato=N''Completata''))
            THROW 54803,''File o operazione gia importati. Nessun materiale e stato aggiunto.'',1;
        DECLARE @Errori TABLE(RigaExcel INT,Campo NVARCHAR(100),Messaggio NVARCHAR(2048));
        INSERT @Errori EXEC dbo.Anagrafiche_Materiali_Importazione_Valida @Righe=@Righe;
        IF EXISTS(SELECT 1 FROM @Errori)
        BEGIN
            DECLARE @Errore NVARCHAR(2048);
            SELECT TOP(1) @Errore=CONCAT(N''Riga '',RigaExcel,N'' - '',Campo,N'': '',Messaggio)
                FROM @Errori ORDER BY RigaExcel,Campo;
            THROW 54804,@Errore,1;
        END;
        INSERT dbo.Materiali(CodiceMateriale,Descrizione,IdUM,TipoMateriale,CostoUnitario,
            GestitoAAcquisto,IdFornitorePredefinito,Attivo,Note,DataCreazione,DataModifica,UtenteCreazione,UtenteModifica)
        SELECT LTRIM(RTRIM(d.Codice)),LTRIM(RTRIM(d.Descrizione)),u.IdUM,d.Tipo,CONVERT(DECIMAL(18,4),d.Costo),
            CASE WHEN d.Acquisto=N''true'' THEN 1 ELSE 0 END,f.IdFornitore,1,NULLIF(LTRIM(RTRIM(d.Note)),N''''),SYSDATETIME(),NULL,@Utente,NULL
        FROM OPENJSON(@Righe) WITH(Codice NVARCHAR(MAX) ''$.CodiceMateriale'',Descrizione NVARCHAR(MAX),
            Tipo NVARCHAR(MAX) ''$.TipoMateriale'',UM NVARCHAR(MAX) ''$.CodiceUM'',Costo NVARCHAR(MAX) ''$.CostoUnitario'',
            Acquisto NVARCHAR(MAX) ''$.GestitoAAcquisto'',Fornitore NVARCHAR(MAX) ''$.CodiceFornitore'',Note NVARCHAR(MAX)) AS d
        INNER JOIN dbo.UnitaMisura AS u WITH(UPDLOCK,HOLDLOCK)
            ON u.CodiceUM = LTRIM(RTRIM(d.UM)) COLLATE __UM_COLLATION__ AND u.Attivo=1
        LEFT JOIN dbo.Fornitori AS f WITH(UPDLOCK,HOLDLOCK)
            ON f.CodiceFornitore = NULLIF(LTRIM(RTRIM(d.Fornitore)),N'''') COLLATE __FORNITORI_COLLATION__ AND f.Attivo=1;
        DECLARE @Numero INT = @@ROWCOUNT;
        IF @Numero <> (SELECT COUNT(*) FROM OPENJSON(@Righe))
            THROW 54805,''Conteggio materiali non corrispondente. Nessun materiale e stato importato.'',1;
        INSERT dbo.MaterialiImportazioni(IdImportazione,NomeFile,ImprontaSha256,Utente,DataOperazione,Stato,NumeroMateriali,Messaggio)
            VALUES(@IdImportazione,@NomeFile,@ImprontaSha256,@Utente,SYSDATETIME(),N''Completata'',@Numero,N''Importazione completata.'');
        COMMIT TRANSACTION;
        SELECT @Numero;
    END TRY
    BEGIN CATCH
        DECLARE @Messaggio NVARCHAR(2048)=LEFT(ERROR_MESSAGE(),2048);
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        IF NOT EXISTS(SELECT 1 FROM dbo.MaterialiImportazioni WHERE IdImportazione=@IdImportazione)
            INSERT dbo.MaterialiImportazioni(IdImportazione,NomeFile,ImprontaSha256,Utente,DataOperazione,Stato,NumeroMateriali,Messaggio)
                VALUES(@IdImportazione,@NomeFile,@ImprontaSha256,@Utente,SYSDATETIME(),N''Rifiutata'',0,@Messaggio);
        THROW;
    END CATCH;
END;';
    SET @Definizione=REPLACE(REPLACE(@Definizione,N'__UM_COLLATION__',@CollationUM),N'__FORNITORI_COLLATION__',@CollationFornitori);
    EXEC sys.sp_executesql @Definizione;
    EXEC sys.sp_executesql N'CREATE OR ALTER TRIGGER dbo.TR_MaterialiImportazioni_Immutabili
        ON dbo.MaterialiImportazioni INSTEAD OF UPDATE, DELETE AS
        BEGIN SET NOCOUNT ON; THROW 54811,''Il registro importazioni non puo essere modificato o eliminato.'',1; END;';
/* PAYLOAD PFW-IMPORT-MATERIALI END */
    INSERT dbo.VersioniSchema(Versione,CodiceIntervento,NomeScript,Descrizione,ImprontaSha256)
        VALUES(@Versione,@Codice,@Script,N'Importazione transazionale nuovi materiali da Excel, validazione e registro esiti.',@Impronta);
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
