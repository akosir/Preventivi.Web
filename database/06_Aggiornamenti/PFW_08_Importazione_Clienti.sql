-- Decisioni 412-416: importazione di nuovi clienti, senza aggiornamenti.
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
    DECLARE @Versione INT=2026120101;
    DECLARE @Codice NVARCHAR(50)=N'PFW-IMPORT-CLIENTI';
    DECLARE @Script NVARCHAR(260)=N'PFW_08_Importazione_Clienti.sql';
    -- SHA-256 del payload fra i marcatori: righe LF, Trim, UTF-8.
    DECLARE @Impronta CHAR(64)='113AE37D3B6867A61F67B9457830C20BDF81D6EF5EB87D1D58CCFA455ED676C2';
    IF OBJECT_ID(N'dbo.VersioniSchema',N'U') IS NULL
        THROW 55110,'Registro VersioniSchema assente.',1;
    IF NOT EXISTS(SELECT 1 FROM dbo.VersioniSchema WITH(UPDLOCK,HOLDLOCK)
        WHERE Versione=2026113002 AND CodiceIntervento=N'PFW-IMPORT-FORNITORI')
        THROW 55110,'Prerequisito 2026113002 non installato.',1;
    IF EXISTS(SELECT 1 FROM dbo.VersioniSchema WHERE Versione>@Versione)
        THROW 55110,'Il database contiene una versione successiva.',1;
    IF EXISTS(SELECT 1 FROM dbo.VersioniSchema WHERE Versione=@Versione AND CodiceIntervento=@Codice AND NomeScript=@Script AND ImprontaSha256=@Impronta)
    BEGIN COMMIT TRANSACTION; RETURN; END;
    IF EXISTS(SELECT 1 FROM dbo.VersioniSchema WHERE Versione=@Versione OR CodiceIntervento=@Codice OR NomeScript=@Script)
        THROW 55110,'Versione registrata con metadati differenti.',1;
/* PAYLOAD PFW-IMPORT-CLIENTI START */
IF OBJECT_ID(N'dbo.ClientiImportazioni',N'U') IS NOT NULL
        THROW 55110,'La tabella ClientiImportazioni esiste senza la versione attesa.',1;
    CREATE TABLE dbo.ClientiImportazioni(
        IdImportazione UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_ClientiImportazioni PRIMARY KEY,
        NomeFile NVARCHAR(260) NOT NULL,ImprontaSha256 CHAR(64) NOT NULL,Utente NVARCHAR(256) NOT NULL,
        DataOperazione DATETIME2(0) NOT NULL,Stato NVARCHAR(12) NOT NULL,
        NumeroClienti INT NOT NULL,Messaggio NVARCHAR(2048) NOT NULL,
        CONSTRAINT CK_ClientiImportazioni_Stato CHECK(Stato IN(N'Completata',N'Rifiutata')),
        CONSTRAINT CK_ClientiImportazioni_Numero CHECK(
            (Stato=N'Completata' AND NumeroClienti>0) OR (Stato=N'Rifiutata' AND NumeroClienti=0)));
    CREATE UNIQUE INDEX UX_ClientiImportazioni_FileCompletato
        ON dbo.ClientiImportazioni(ImprontaSha256) WHERE Stato=N'Completata';
    DECLARE @CollationClienti SYSNAME=(SELECT collation_name FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.Clienti') AND name=N'CodiceCliente');
    IF @CollationClienti IS NULL OR NOT EXISTS(SELECT 1 FROM sys.fn_helpcollations() WHERE name=@CollationClienti)
        THROW 55110,'Colonna codice cliente non disponibile.',1;
    DECLARE @Definizione NVARCHAR(MAX);
    SET @Definizione=N'CREATE OR ALTER PROCEDURE dbo.Clienti_Importazione_Valida
    @Righe NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    IF ISNULL(ISJSON(@Righe),0) <> 1 OR LEFT(LTRIM(@Righe),1) <> N''[''
        THROW 55101,''Formato del contenuto clienti non valido.'',1;
    IF EXISTS(SELECT 1 FROM OPENJSON(@Righe) WHERE type <> 5)
        THROW 55101,''Ogni riga deve contenere i dati di un cliente.'',1;
    DECLARE @Dati TABLE(RigaExcel INT,Codice NVARCHAR(MAX),RagioneSociale NVARCHAR(MAX),PartitaIVA NVARCHAR(MAX),CodiceFiscale NVARCHAR(MAX),Indirizzo NVARCHAR(MAX),CAP NVARCHAR(MAX),Citta NVARCHAR(MAX),Provincia NVARCHAR(MAX),Telefono NVARCHAR(MAX),Email NVARCHAR(MAX));
    INSERT @Dati
    SELECT TRY_CONVERT(INT,RigaExcel),LTRIM(RTRIM(Codice)),LTRIM(RTRIM(RagioneSociale)),NULLIF(LTRIM(RTRIM(PartitaIVA)),N''''),NULLIF(LTRIM(RTRIM(CodiceFiscale)),N''''),NULLIF(LTRIM(RTRIM(Indirizzo)),N''''),NULLIF(LTRIM(RTRIM(CAP)),N''''),NULLIF(LTRIM(RTRIM(Citta)),N''''),NULLIF(LTRIM(RTRIM(Provincia)),N''''),NULLIF(LTRIM(RTRIM(Telefono)),N''''),NULLIF(LTRIM(RTRIM(Email)),N'''')
    FROM OPENJSON(@Righe) WITH(RigaExcel NVARCHAR(MAX),Codice NVARCHAR(MAX) ''$.CodiceCliente'',
        RagioneSociale NVARCHAR(MAX),PartitaIVA NVARCHAR(MAX),CodiceFiscale NVARCHAR(MAX),Indirizzo NVARCHAR(MAX),CAP NVARCHAR(MAX),Citta NVARCHAR(MAX),Provincia NVARCHAR(MAX),Telefono NVARCHAR(MAX),Email NVARCHAR(MAX));
    DECLARE @Errori TABLE(RigaExcel INT,Campo NVARCHAR(100),Messaggio NVARCHAR(2048));
    IF NOT EXISTS(SELECT 1 FROM @Dati) INSERT @Errori VALUES(0,N''Righe'',N''Inserire almeno un cliente.'');
    INSERT @Errori SELECT ISNULL(RigaExcel,0),N''Riga'',N''Numero riga Excel non valido.''
        FROM @Dati WHERE RigaExcel IS NULL OR RigaExcel < 2 OR RigaExcel > 1048576;
    INSERT @Errori SELECT RigaExcel,N''Riga'',N''Numero riga duplicato nel file.''
        FROM @Dati GROUP BY RigaExcel HAVING COUNT(*) > 1;
    INSERT @Errori SELECT RigaExcel,N''Codice'',N''Codice obbligatorio, massimo 30 caratteri.''
        FROM @Dati WHERE NULLIF(Codice,N'''') IS NULL OR DATALENGTH(Codice) > 60;
    INSERT @Errori SELECT RigaExcel,N''Ragione sociale'',N''Ragione sociale obbligatoria, massimo 150 caratteri.''
        FROM @Dati WHERE NULLIF(RagioneSociale,N'''') IS NULL OR DATALENGTH(RagioneSociale) > 300;
    INSERT @Errori SELECT RigaExcel,N''Partita IVA'',N''Massimo 20 caratteri.''
        FROM @Dati WHERE DATALENGTH(PartitaIVA) > 40;
    INSERT @Errori SELECT RigaExcel,N''Codice fiscale'',N''Massimo 20 caratteri.''
        FROM @Dati WHERE DATALENGTH(CodiceFiscale) > 40;
    INSERT @Errori SELECT RigaExcel,N''Indirizzo'',N''Massimo 150 caratteri.''
        FROM @Dati WHERE DATALENGTH(Indirizzo) > 300;
    INSERT @Errori SELECT RigaExcel,N''CAP'',N''Massimo 10 caratteri.''
        FROM @Dati WHERE DATALENGTH(CAP) > 20;
    INSERT @Errori SELECT RigaExcel,N''Città'',N''Massimo 100 caratteri.''
        FROM @Dati WHERE DATALENGTH(Citta) > 200;
    INSERT @Errori SELECT RigaExcel,N''Provincia'',N''Massimo 10 caratteri.''
        FROM @Dati WHERE DATALENGTH(Provincia) > 20;
    INSERT @Errori SELECT RigaExcel,N''Telefono'',N''Massimo 50 caratteri.''
        FROM @Dati WHERE DATALENGTH(Telefono) > 100;
    INSERT @Errori SELECT RigaExcel,N''Email'',N''Massimo 150 caratteri.''
        FROM @Dati WHERE DATALENGTH(Email) > 300;
    -- Stesso controllo strutturale di EmailAddressAttribute: un solo @ interno,
    -- senza CR/LF. Nessuna verifica di esistenza o recapito dell''indirizzo.
    INSERT @Errori SELECT RigaExcel,N''Email'',N''Inserire un indirizzo email valido.''
        FROM @Dati WHERE Email IS NOT NULL AND
            (CHARINDEX(N''@'',Email) <= 1 OR CHARINDEX(N''@'',Email) >= LEN(Email)
             OR LEN(Email)-LEN(REPLACE(Email,N''@'',N'''')) <> 1
             OR CHARINDEX(NCHAR(13),Email)>0 OR CHARINDEX(NCHAR(10),Email)>0);
    INSERT @Errori SELECT RigaExcel,N''Codice'',N''Codice duplicato nel file.''
        FROM (SELECT RigaExcel,Codice,COUNT(*) OVER(PARTITION BY Codice COLLATE __CLIENTI_COLLATION__) AS Numero FROM @Dati) AS d
        WHERE d.Numero > 1 AND NULLIF(d.Codice,N'''') IS NOT NULL;
    INSERT @Errori SELECT d.RigaExcel,N''Codice'',N''Codice gia presente, anche se non attivo. Nessun aggiornamento automatico.''
        FROM @Dati AS d WHERE EXISTS(SELECT 1 FROM dbo.Clienti WITH(UPDLOCK,HOLDLOCK)
            WHERE CodiceCliente = d.Codice COLLATE __CLIENTI_COLLATION__);
    SELECT ISNULL(RigaExcel,0) AS RigaExcel,Campo,Messaggio FROM @Errori ORDER BY RigaExcel,Campo;
END;';
    SET @Definizione=REPLACE(@Definizione,N'__CLIENTI_COLLATION__',@CollationClienti);
    EXEC sys.sp_executesql @Definizione;
    SET @Definizione=N'CREATE OR ALTER PROCEDURE dbo.Clienti_Importazione_Applica
    @IdImportazione UNIQUEIDENTIFIER,@NomeFile NVARCHAR(260),@ImprontaSha256 CHAR(64),
    @Utente NVARCHAR(256),@Righe NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @@TRANCOUNT <> 0 THROW 55101,''Avviare l''''importazione senza una transazione esterna.'',1;
    SET @NomeFile = NULLIF(LTRIM(RTRIM(@NomeFile)),N'''');
    SET @Utente = NULLIF(LTRIM(RTRIM(@Utente)),N'''');
    SET @ImprontaSha256 = UPPER(@ImprontaSha256);
    IF @IdImportazione IS NULL OR @NomeFile IS NULL OR @Utente IS NULL
       OR LOWER(RIGHT(@NomeFile,5)) <> N''.xlsx'' OR @ImprontaSha256 IS NULL
       OR LEN(@ImprontaSha256) <> 64 OR @ImprontaSha256 LIKE ''%[^0-9A-F]%''
        THROW 55101,''Metadati importazione non validi.'',1;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Blocco INT;
        EXEC @Blocco = sys.sp_getapplock @Resource=N''PFW-Importazione-Clienti'',
            @LockMode=N''Exclusive'',@LockOwner=N''Transaction'',@LockTimeout=10000;
        IF @Blocco < 0 THROW 55102,''Importazione in corso. Riprovare dopo una nuova anteprima.'',1;
        IF EXISTS(SELECT 1 FROM dbo.ClientiImportazioni WITH(UPDLOCK,HOLDLOCK)
            WHERE IdImportazione=@IdImportazione OR (ImprontaSha256=@ImprontaSha256 AND Stato=N''Completata''))
            THROW 55103,''File o operazione gia importati. Nessun cliente e stato aggiunto.'',1;
        DECLARE @Errori TABLE(RigaExcel INT,Campo NVARCHAR(100),Messaggio NVARCHAR(2048));
        INSERT @Errori EXEC dbo.Clienti_Importazione_Valida @Righe=@Righe;
        IF EXISTS(SELECT 1 FROM @Errori)
        BEGIN
            DECLARE @Errore NVARCHAR(2048);
            SELECT TOP(1) @Errore=CONCAT(N''Riga '',RigaExcel,N'' - '',Campo,N'': '',Messaggio)
                FROM @Errori ORDER BY RigaExcel,Campo;
            THROW 55104,@Errore,1;
        END;
        INSERT dbo.Clienti(CodiceCliente,RagioneSociale,PartitaIVA,CodiceFiscale,Indirizzo,CAP,Citta,Provincia,Telefono,Email,
            Attivo,DataCreazione,DataModifica)
        SELECT LTRIM(RTRIM(d.Codice)),LTRIM(RTRIM(d.RagioneSociale)),NULLIF(LTRIM(RTRIM(d.PartitaIVA)),N''''),NULLIF(LTRIM(RTRIM(d.CodiceFiscale)),N''''),NULLIF(LTRIM(RTRIM(d.Indirizzo)),N''''),NULLIF(LTRIM(RTRIM(d.CAP)),N''''),NULLIF(LTRIM(RTRIM(d.Citta)),N''''),NULLIF(LTRIM(RTRIM(d.Provincia)),N''''),NULLIF(LTRIM(RTRIM(d.Telefono)),N''''),NULLIF(LTRIM(RTRIM(d.Email)),N''''),
            1,SYSDATETIME(),NULL
        FROM OPENJSON(@Righe) WITH(Codice NVARCHAR(MAX) ''$.CodiceCliente'',RagioneSociale NVARCHAR(MAX),PartitaIVA NVARCHAR(MAX),CodiceFiscale NVARCHAR(MAX),Indirizzo NVARCHAR(MAX),CAP NVARCHAR(MAX),Citta NVARCHAR(MAX),Provincia NVARCHAR(MAX),Telefono NVARCHAR(MAX),Email NVARCHAR(MAX)) AS d;
        DECLARE @Numero INT = @@ROWCOUNT;
        IF @Numero <> (SELECT COUNT(*) FROM OPENJSON(@Righe))
            THROW 55105,''Conteggio clienti non corrispondente. Nessun cliente e stato importato.'',1;
        INSERT dbo.ClientiImportazioni(IdImportazione,NomeFile,ImprontaSha256,Utente,DataOperazione,Stato,NumeroClienti,Messaggio)
            VALUES(@IdImportazione,@NomeFile,@ImprontaSha256,@Utente,SYSDATETIME(),N''Completata'',@Numero,N''Importazione completata.'');
        COMMIT TRANSACTION;
        SELECT @Numero;
    END TRY
    BEGIN CATCH
        DECLARE @Messaggio NVARCHAR(2048)=LEFT(ERROR_MESSAGE(),2048);
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        IF NOT EXISTS(SELECT 1 FROM dbo.ClientiImportazioni WHERE IdImportazione=@IdImportazione)
            INSERT dbo.ClientiImportazioni(IdImportazione,NomeFile,ImprontaSha256,Utente,DataOperazione,Stato,NumeroClienti,Messaggio)
                VALUES(@IdImportazione,@NomeFile,@ImprontaSha256,@Utente,SYSDATETIME(),N''Rifiutata'',0,@Messaggio);
        THROW;
    END CATCH;
END;';
    SET @Definizione=REPLACE(@Definizione,N'__CLIENTI_COLLATION__',@CollationClienti);
    EXEC sys.sp_executesql @Definizione;
    EXEC sys.sp_executesql N'CREATE OR ALTER TRIGGER dbo.TR_ClientiImportazioni_Immutabili
        ON dbo.ClientiImportazioni INSTEAD OF UPDATE, DELETE AS
        BEGIN SET NOCOUNT ON; THROW 55111,''Il registro importazioni non puo essere modificato o eliminato.'',1; END;';
/* PAYLOAD PFW-IMPORT-CLIENTI END */
    INSERT dbo.VersioniSchema(Versione,CodiceIntervento,NomeScript,Descrizione,ImprontaSha256)
        VALUES(@Versione,@Codice,@Script,N'Importazione transazionale nuovi clienti da Excel, validazione e registro esiti.',@Impronta);
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
