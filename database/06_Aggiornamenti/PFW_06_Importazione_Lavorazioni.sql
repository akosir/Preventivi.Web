-- Decisioni 402-406: importazione di nuove lavorazioni, senza aggiornamenti.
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
    DECLARE @Versione INT=2026113001;
    DECLARE @Codice NVARCHAR(50)=N'PFW-IMPORT-LAVORAZIONI';
    DECLARE @Script NVARCHAR(260)=N'PFW_06_Importazione_Lavorazioni.sql';
    -- SHA-256 del payload fra i marcatori: righe LF, Trim, UTF-8.
    DECLARE @Impronta CHAR(64)='6FBD6A20F53F330BB692D64805B25FAC08F85724F7EC0689D9DD919A9A5A44C7';
    IF OBJECT_ID(N'dbo.VersioniSchema',N'U') IS NULL
        THROW 54910,'Registro VersioniSchema assente.',1;
    IF NOT EXISTS(SELECT 1 FROM dbo.VersioniSchema WITH(UPDLOCK,HOLDLOCK)
        WHERE Versione=2026112801 AND CodiceIntervento=N'PFW-IMPORT-MATERIALI')
        THROW 54910,'Prerequisito 2026112801 non installato.',1;
    IF EXISTS(SELECT 1 FROM dbo.VersioniSchema WHERE Versione>@Versione)
        THROW 54910,'Il database contiene una versione successiva.',1;
    IF EXISTS(SELECT 1 FROM dbo.VersioniSchema WHERE Versione=@Versione AND CodiceIntervento=@Codice AND NomeScript=@Script AND ImprontaSha256=@Impronta)
    BEGIN COMMIT TRANSACTION; RETURN; END;
    IF EXISTS(SELECT 1 FROM dbo.VersioniSchema WHERE Versione=@Versione OR CodiceIntervento=@Codice OR NomeScript=@Script)
        THROW 54910,'Versione registrata con metadati differenti.',1;
/* PAYLOAD PFW-IMPORT-LAVORAZIONI START */
IF OBJECT_ID(N'dbo.LavorazioniImportazioni',N'U') IS NOT NULL
        THROW 54910,'La tabella LavorazioniImportazioni esiste senza la versione attesa.',1;
    CREATE TABLE dbo.LavorazioniImportazioni(
        IdImportazione UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_LavorazioniImportazioni PRIMARY KEY,
        NomeFile NVARCHAR(260) NOT NULL,ImprontaSha256 CHAR(64) NOT NULL,Utente NVARCHAR(256) NOT NULL,
        DataOperazione DATETIME2(0) NOT NULL,Stato NVARCHAR(12) NOT NULL,
        NumeroLavorazioni INT NOT NULL,Messaggio NVARCHAR(2048) NOT NULL,
        CONSTRAINT CK_LavorazioniImportazioni_Stato CHECK(Stato IN(N'Completata',N'Rifiutata')),
        CONSTRAINT CK_LavorazioniImportazioni_Numero CHECK(
            (Stato=N'Completata' AND NumeroLavorazioni>0) OR (Stato=N'Rifiutata' AND NumeroLavorazioni=0)));
    CREATE UNIQUE INDEX UX_LavorazioniImportazioni_FileCompletato
        ON dbo.LavorazioniImportazioni(ImprontaSha256) WHERE Stato=N'Completata';
    DECLARE @CollationLavorazioni SYSNAME=(SELECT collation_name FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.Lavorazioni') AND name=N'CodiceLavorazione');
    DECLARE @CollationFornitori SYSNAME=(SELECT collation_name FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.Fornitori') AND name=N'CodiceFornitore');
    IF @CollationLavorazioni IS NULL OR @CollationFornitori IS NULL
        OR NOT EXISTS(SELECT 1 FROM sys.fn_helpcollations() WHERE name=@CollationLavorazioni)
        OR NOT EXISTS(SELECT 1 FROM sys.fn_helpcollations() WHERE name=@CollationFornitori)
        THROW 54910,'Colonne codice lavorazione/fornitore non disponibili.',1;
    DECLARE @Definizione NVARCHAR(MAX);
    SET @Definizione=N'CREATE OR ALTER PROCEDURE dbo.Anagrafiche_Lavorazioni_Importazione_Valida
    @Righe NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    IF ISNULL(ISJSON(@Righe),0) <> 1 OR LEFT(LTRIM(@Righe),1) <> N''[''
        THROW 54901, ''Formato del contenuto lavorazioni non valido.'', 1;
    IF EXISTS(SELECT 1 FROM OPENJSON(@Righe) WHERE type <> 5)
        THROW 54901, ''Ogni riga deve contenere i dati di una lavorazione.'', 1;
    DECLARE @Dati TABLE(RigaExcel INT, Codice NVARCHAR(MAX), Descrizione NVARCHAR(MAX),
        Tipo NVARCHAR(MAX), Costo NVARCHAR(MAX), Setup NVARCHAR(MAX), Pezzo NVARCHAR(MAX),
        Acquisto NVARCHAR(MAX), Fornitore NVARCHAR(MAX), Note NVARCHAR(MAX));
    INSERT @Dati
    SELECT TRY_CONVERT(INT,RigaExcel),LTRIM(RTRIM(Codice)),LTRIM(RTRIM(Descrizione)),LTRIM(RTRIM(Tipo)),
        Costo,Setup,Pezzo,Acquisto,NULLIF(LTRIM(RTRIM(Fornitore)),N''''),Note
    FROM OPENJSON(@Righe) WITH(RigaExcel NVARCHAR(MAX),Codice NVARCHAR(MAX) ''$.CodiceLavorazione'',
        Descrizione NVARCHAR(MAX),Tipo NVARCHAR(MAX) ''$.InternaEsterna'',Costo NVARCHAR(MAX) ''$.CostoOrarioStandard'',
        Setup NVARCHAR(MAX) ''$.TempoSetupMinDefault'',Pezzo NVARCHAR(MAX) ''$.TempoPezzoMinDefault'',
        Acquisto NVARCHAR(MAX) ''$.AcquistabileEsterna'',Fornitore NVARCHAR(MAX) ''$.CodiceFornitore'',Note NVARCHAR(MAX));
    DECLARE @Errori TABLE(RigaExcel INT, Campo NVARCHAR(100), Messaggio NVARCHAR(2048));
    IF NOT EXISTS(SELECT 1 FROM @Dati) INSERT @Errori VALUES(0,N''Righe'',N''Inserire almeno una lavorazione.'');
    INSERT @Errori SELECT ISNULL(RigaExcel,0),N''Riga'',N''Numero riga Excel non valido.''
        FROM @Dati WHERE RigaExcel IS NULL OR RigaExcel < 2 OR RigaExcel > 1048576;
    INSERT @Errori SELECT RigaExcel,N''Riga'',N''Numero riga duplicato nel file.''
        FROM @Dati GROUP BY RigaExcel HAVING COUNT(*) > 1;
    INSERT @Errori SELECT RigaExcel,N''Codice'',N''Codice obbligatorio, massimo 50 caratteri.''
        FROM @Dati WHERE NULLIF(Codice,N'''') IS NULL OR DATALENGTH(Codice) > 100;
    INSERT @Errori SELECT RigaExcel,N''Descrizione'',N''Descrizione obbligatoria, massimo 150 caratteri.''
        FROM @Dati WHERE NULLIF(Descrizione,N'''') IS NULL OR DATALENGTH(Descrizione) > 300;
    INSERT @Errori SELECT RigaExcel,N''Interna/Esterna'',N''Selezionare Interna oppure Esterna.''
        FROM @Dati WHERE Tipo IS NULL OR Tipo COLLATE Latin1_General_100_BIN2 NOT IN(N''Interna'',N''Esterna'');
    INSERT @Errori SELECT RigaExcel,N''Fornitore'',N''Massimo 30 caratteri.''
        FROM @Dati WHERE DATALENGTH(Fornitore) > 60;
    INSERT @Errori SELECT RigaExcel,N''Note'',N''Massimo 500 caratteri.''
        FROM @Dati WHERE DATALENGTH(Note) > 1000;
    INSERT @Errori SELECT RigaExcel,N''Costo orario'',N''Valore non negativo, compatibile con DECIMAL(18,4), senza arrotondamenti.''
        FROM @Dati WHERE NULLIF(LTRIM(RTRIM(Costo)),N'''') IS NULL OR TRY_CONVERT(DECIMAL(38,18),Costo) IS NULL
        OR TRY_CONVERT(DECIMAL(18,4),Costo) IS NULL OR TRY_CONVERT(DECIMAL(38,18),Costo) < 0
        OR Costo COLLATE Latin1_General_100_BIN2 LIKE N''%[^0-9.]%''
        OR LEN(Costo)-LEN(REPLACE(Costo,N''.'',N'''')) > 1
        OR (CHARINDEX(N''.'',Costo) > 0 AND SUBSTRING(Costo,CHARINDEX(N''.'',Costo)+5,LEN(Costo)) COLLATE Latin1_General_100_BIN2 LIKE N''%[^0]%'')
        OR TRY_CONVERT(DECIMAL(38,18),Costo) <> TRY_CONVERT(DECIMAL(18,4),Costo);
    INSERT @Errori SELECT RigaExcel,N''Setup min'',N''Valore non negativo, compatibile con DECIMAL(18,2), senza arrotondamenti.''
        FROM @Dati WHERE NULLIF(LTRIM(RTRIM(Setup)),N'''') IS NULL OR TRY_CONVERT(DECIMAL(38,18),Setup) IS NULL
        OR TRY_CONVERT(DECIMAL(18,2),Setup) IS NULL OR TRY_CONVERT(DECIMAL(38,18),Setup) < 0
        OR Setup COLLATE Latin1_General_100_BIN2 LIKE N''%[^0-9.]%''
        OR LEN(Setup)-LEN(REPLACE(Setup,N''.'',N'''')) > 1
        OR (CHARINDEX(N''.'',Setup) > 0 AND SUBSTRING(Setup,CHARINDEX(N''.'',Setup)+3,LEN(Setup)) COLLATE Latin1_General_100_BIN2 LIKE N''%[^0]%'')
        OR TRY_CONVERT(DECIMAL(38,18),Setup) <> TRY_CONVERT(DECIMAL(18,2),Setup);
    INSERT @Errori SELECT RigaExcel,N''Tempo pezzo min'',N''Valore non negativo, compatibile con DECIMAL(18,4), senza arrotondamenti.''
        FROM @Dati WHERE NULLIF(LTRIM(RTRIM(Pezzo)),N'''') IS NULL OR TRY_CONVERT(DECIMAL(38,18),Pezzo) IS NULL
        OR TRY_CONVERT(DECIMAL(18,4),Pezzo) IS NULL OR TRY_CONVERT(DECIMAL(38,18),Pezzo) < 0
        OR Pezzo COLLATE Latin1_General_100_BIN2 LIKE N''%[^0-9.]%''
        OR LEN(Pezzo)-LEN(REPLACE(Pezzo,N''.'',N'''')) > 1
        OR (CHARINDEX(N''.'',Pezzo) > 0 AND SUBSTRING(Pezzo,CHARINDEX(N''.'',Pezzo)+5,LEN(Pezzo)) COLLATE Latin1_General_100_BIN2 LIKE N''%[^0]%'')
        OR TRY_CONVERT(DECIMAL(38,18),Pezzo) <> TRY_CONVERT(DECIMAL(18,4),Pezzo);

    INSERT @Errori SELECT RigaExcel,N''Acquistabile esternamente'',N''Selezionare Si oppure No.''
        FROM @Dati WHERE Acquisto IS NULL OR Acquisto COLLATE Latin1_General_100_BIN2 NOT IN(N''true'',N''false'');
    INSERT @Errori SELECT RigaExcel,N''Fornitore'',N''Il fornitore e ammesso solo con acquisto esterno Si.''
        FROM @Dati WHERE Fornitore IS NOT NULL AND Acquisto <> N''true'';
    INSERT @Errori SELECT RigaExcel,N''Codice'',N''Codice duplicato nel file.''
        FROM (SELECT RigaExcel,Codice,COUNT(*) OVER(PARTITION BY Codice COLLATE __LAVORAZIONI_COLLATION__) AS Numero FROM @Dati) AS d
        WHERE d.Numero > 1 AND NULLIF(d.Codice,N'''') IS NOT NULL;
    INSERT @Errori SELECT d.RigaExcel,N''Codice'',N''Codice gia presente, anche se non attivo. Nessun aggiornamento automatico.''
        FROM @Dati AS d WHERE EXISTS(SELECT 1 FROM dbo.Lavorazioni WITH(UPDLOCK,HOLDLOCK)
            WHERE CodiceLavorazione = d.Codice COLLATE __LAVORAZIONI_COLLATION__);
    INSERT @Errori SELECT d.RigaExcel,N''Fornitore'',N''Fornitore inesistente o non attivo.''
        FROM @Dati AS d WHERE d.Fornitore IS NOT NULL AND NOT EXISTS(SELECT 1 FROM dbo.Fornitori WITH(UPDLOCK,HOLDLOCK)
            WHERE CodiceFornitore = d.Fornitore COLLATE __FORNITORI_COLLATION__ AND Attivo = 1);
    SELECT ISNULL(RigaExcel,0) AS RigaExcel,Campo,Messaggio FROM @Errori ORDER BY RigaExcel,Campo;
END;';
    SET @Definizione=REPLACE(REPLACE(@Definizione,N'__LAVORAZIONI_COLLATION__',@CollationLavorazioni),N'__FORNITORI_COLLATION__',@CollationFornitori);
    EXEC sys.sp_executesql @Definizione;
    SET @Definizione=N'CREATE OR ALTER PROCEDURE dbo.Anagrafiche_Lavorazioni_Importazione_Applica
    @IdImportazione UNIQUEIDENTIFIER,@NomeFile NVARCHAR(260),@ImprontaSha256 CHAR(64),
    @Utente NVARCHAR(256),@Righe NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @@TRANCOUNT <> 0 THROW 54901,''Avviare l''''importazione senza una transazione esterna.'',1;
    SET @NomeFile = NULLIF(LTRIM(RTRIM(@NomeFile)),N'''');
    SET @Utente = NULLIF(LTRIM(RTRIM(@Utente)),N'''');
    SET @ImprontaSha256 = UPPER(@ImprontaSha256);
    IF @IdImportazione IS NULL OR @NomeFile IS NULL OR @Utente IS NULL
       OR LOWER(RIGHT(@NomeFile,5)) <> N''.xlsx'' OR @ImprontaSha256 IS NULL
       OR LEN(@ImprontaSha256) <> 64 OR @ImprontaSha256 LIKE ''%[^0-9A-F]%''
        THROW 54901,''Metadati importazione non validi.'',1;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Blocco INT;
        EXEC @Blocco = sys.sp_getapplock @Resource=N''PFW-Importazione-Lavorazioni'',
            @LockMode=N''Exclusive'',@LockOwner=N''Transaction'',@LockTimeout=10000;
        IF @Blocco < 0 THROW 54902,''Importazione in corso. Riprovare dopo una nuova anteprima.'',1;
        IF EXISTS(SELECT 1 FROM dbo.LavorazioniImportazioni WITH(UPDLOCK,HOLDLOCK)
            WHERE IdImportazione=@IdImportazione OR (ImprontaSha256=@ImprontaSha256 AND Stato=N''Completata''))
            THROW 54903,''File o operazione gia importati. Nessuna lavorazione e stata aggiunta.'',1;
        DECLARE @Errori TABLE(RigaExcel INT,Campo NVARCHAR(100),Messaggio NVARCHAR(2048));
        INSERT @Errori EXEC dbo.Anagrafiche_Lavorazioni_Importazione_Valida @Righe=@Righe;
        IF EXISTS(SELECT 1 FROM @Errori)
        BEGIN
            DECLARE @Errore NVARCHAR(2048);
            SELECT TOP(1) @Errore=CONCAT(N''Riga '',RigaExcel,N'' - '',Campo,N'': '',Messaggio)
                FROM @Errori ORDER BY RigaExcel,Campo;
            THROW 54904,@Errore,1;
        END;
        INSERT dbo.Lavorazioni(CodiceLavorazione,Descrizione,InternaEsterna,
            CostoOrarioStandard,TempoSetupMinDefault,TempoPezzoMinDefault,AcquistabileEsterna,
            IdFornitorePredefinito,Attiva,Note,DataCreazione,DataModifica,UtenteCreazione,UtenteModifica)
        SELECT LTRIM(RTRIM(d.Codice)),LTRIM(RTRIM(d.Descrizione)),LTRIM(RTRIM(d.Tipo)),
            CONVERT(DECIMAL(18,4),d.Costo),CONVERT(DECIMAL(18,2),d.Setup),CONVERT(DECIMAL(18,4),d.Pezzo),
            CASE WHEN d.Acquisto=N''true'' THEN 1 ELSE 0 END,f.IdFornitore,1,NULLIF(LTRIM(RTRIM(d.Note)),N''''),SYSDATETIME(),NULL,@Utente,NULL
        FROM OPENJSON(@Righe) WITH(Codice NVARCHAR(MAX) ''$.CodiceLavorazione'',Descrizione NVARCHAR(MAX),
            Tipo NVARCHAR(MAX) ''$.InternaEsterna'',Costo NVARCHAR(MAX) ''$.CostoOrarioStandard'',
            Setup NVARCHAR(MAX) ''$.TempoSetupMinDefault'',Pezzo NVARCHAR(MAX) ''$.TempoPezzoMinDefault'',
            Acquisto NVARCHAR(MAX) ''$.AcquistabileEsterna'',Fornitore NVARCHAR(MAX) ''$.CodiceFornitore'',Note NVARCHAR(MAX)) AS d
        LEFT JOIN dbo.Fornitori AS f WITH(UPDLOCK,HOLDLOCK)
            ON f.CodiceFornitore = NULLIF(LTRIM(RTRIM(d.Fornitore)),N'''') COLLATE __FORNITORI_COLLATION__ AND f.Attivo=1;
        DECLARE @Numero INT = @@ROWCOUNT;
        IF @Numero <> (SELECT COUNT(*) FROM OPENJSON(@Righe))
            THROW 54905,''Conteggio lavorazioni non corrispondente. Nessuna lavorazione e stata importata.'',1;
        INSERT dbo.LavorazioniImportazioni(IdImportazione,NomeFile,ImprontaSha256,Utente,DataOperazione,Stato,NumeroLavorazioni,Messaggio)
            VALUES(@IdImportazione,@NomeFile,@ImprontaSha256,@Utente,SYSDATETIME(),N''Completata'',@Numero,N''Importazione completata.'');
        COMMIT TRANSACTION;
        SELECT @Numero;
    END TRY
    BEGIN CATCH
        DECLARE @Messaggio NVARCHAR(2048)=LEFT(ERROR_MESSAGE(),2048);
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        IF NOT EXISTS(SELECT 1 FROM dbo.LavorazioniImportazioni WHERE IdImportazione=@IdImportazione)
            INSERT dbo.LavorazioniImportazioni(IdImportazione,NomeFile,ImprontaSha256,Utente,DataOperazione,Stato,NumeroLavorazioni,Messaggio)
                VALUES(@IdImportazione,@NomeFile,@ImprontaSha256,@Utente,SYSDATETIME(),N''Rifiutata'',0,@Messaggio);
        THROW;
    END CATCH;
END;';
    SET @Definizione=REPLACE(@Definizione,N'__FORNITORI_COLLATION__',@CollationFornitori);
    EXEC sys.sp_executesql @Definizione;
    EXEC sys.sp_executesql N'CREATE OR ALTER TRIGGER dbo.TR_LavorazioniImportazioni_Immutabili
        ON dbo.LavorazioniImportazioni INSTEAD OF UPDATE, DELETE AS
        BEGIN SET NOCOUNT ON; THROW 54911,''Il registro importazioni non puo essere modificato o eliminato.'',1; END;';
/* PAYLOAD PFW-IMPORT-LAVORAZIONI END */
    INSERT dbo.VersioniSchema(Versione,CodiceIntervento,NomeScript,Descrizione,ImprontaSha256)
        VALUES(@Versione,@Codice,@Script,N'Importazione transazionale nuove lavorazioni da Excel, validazione e registro esiti.',@Impronta);
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
