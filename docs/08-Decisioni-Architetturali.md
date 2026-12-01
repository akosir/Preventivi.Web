# 08 — Registro delle decisioni architetturali

## 1. Scopo e classificazione

Il registro raccoglie le decisioni approvate di Preventivi.Web e mantiene separati i riscontri sull’implementazione e le proposte ancora da valutare.

- **[D] Decisione approvata:** disposizione già documentata come decisione o approvata esplicitamente.
- **[C] Implementazione o riscontro documentale:** descrizione dello stato rilevato, che non costituisce automaticamente una decisione.
- **[P] Proposta:** indicazione da valutare, priva di approvazione implicita.

L’inserimento di una descrizione tecnica nel repository non la trasforma automaticamente in una decisione approvata.

### Fonti del consolidamento

- `AGENTS.md`
- `README.md`
- `docs/01-Architettura.md`
- `docs/03-Workspace.md`
- Versione precedente di questo registro.
- `database/README.md`

**[C]** Il confronto documentale si riferisce al commit `26f32564bab9f62616cf4f3fe881b5dbfb97749d`, sul branch `feature/workspace-preventivo`.

**[C]** Le note sull’implementazione riprendono i riscontri documentati in `docs/01-Architettura.md`; non attestano lo stato del database installato.

### Identificativi e tracciabilità

**[P]** Conservare gli identificativi storici `Decisione 001–005`, `DA-009` e `DA-011`.

**[P]** Per le decisioni già approvate ma ancora assenti dal registro, utilizzare gli identificativi proposti `DA-012–DA-020`. L’assegnazione degli identificativi è editoriale; non rappresenta una nuova approvazione dei contenuti.

**[C]** Le fonti consultate non documentano decisioni corrispondenti ai numeri 006, 007, 008 e 010. Non viene ricostruito alcun contenuto per colmare questi intervalli.

**[C]** Le date originarie di approvazione delle decisioni storiche non sono riportate nel registro. I commit di documentazione non devono essere utilizzati automaticamente come date di approvazione.

## 2. Indice delle decisioni

Tutte le voci della tabella raccolgono contenuti già approvati o già classificati come decisioni nelle fonti.

| Identificativo | Oggetto | Provenienza |
|---|---|---|
| Decisione 001 | Razor Partial come componente base | Registro esistente |
| Decisione 002 | Model in italiano | Registro esistente |
| Decisione 003 | Prefisso CSS `pfw-` | Registro esistente |
| Decisione 004 | Sidebar gerarchica | Registro esistente |
| Decisione 005 | Separazione Workspace e Sidebar | Registro esistente |
| DA-009 | Application Shell | Registro esistente |
| DA-011 | Layout Engine e UI Components | Registro esistente |
| DA-012 | Tecnologie del progetto | README e AGENTS |
| DA-013 | Principi del Workspace e riutilizzabilità PFW | Workspace e AGENTS |
| DA-014 | Conservazione e organizzazione degli script SQL | Database README e AGENTS |
| DA-015 | Parametri gestionali centralizzati | Approvazione esplicita riportata in AGENTS |
| DA-016 | Eliminazione definitiva degli allegati | Approvazione esplicita riportata in AGENTS |
| DA-017 | Gestione degli errori funzionali | Approvazione esplicita riportata in AGENTS |
| DA-018 | Prosecuzione esclusivamente Web | Approvazione esplicita riportata in AGENTS |
| DA-019 | Continuità documentale | Approvazione esplicita riportata in AGENTS |
| DA-020 | Registrazione delle nuove decisioni | Approvazione esplicita riportata in AGENTS |
| DA-021 | Baseline completa dello schema SQL | Approvazione esplicita TEC-002 |
| DA-022 | Regole obbligatorie dell'interfaccia Preventivi | Approvazione esplicita nella sessione Work |
| DA-023 | Versionamento esplicito dello schema database | Approvazione esplicita nella sessione Work |
| DA-024 | Label funzionali leggibili | Approvazione esplicita nella sessione Work |
| DA-025 | Applicazione Android Preventivi Mobile | Approvazione esplicita nella sessione Work |

## 3. Decisioni storiche conservate

### Decisione 001 — Componente base PFW

**Stato:** [D] Approvata, già presente nel registro.

**Decisione**

Il PFW utilizza Razor Partial come componente base.

**Fonte:** versione precedente di questo registro.

### Decisione 002 — Lingua dei Model

**Stato:** [D] Approvata, già presente nel registro.

**Decisione**

I Model sono in italiano.

**Fonte:** versione precedente di questo registro.

### Decisione 003 — Convenzione CSS

**Stato:** [D] Approvata, già presente nel registro.

**Decisione**

Le classi CSS utilizzano prefisso `pfw-`.

**Fonte:** versione precedente di questo registro.

### Decisione 004 — Sidebar

**Stato:** [D] Approvata, già presente nel registro.

**Decisione**

Sidebar gerarchica con gruppi espandibili.

**Fonte:** versione precedente di questo registro.

### Decisione 005 — Workspace e Sidebar

**Stato:** [D] Approvata, già presente nel registro.

**Decisione**

Workspace separato dalla Sidebar.

**Fonte:** versione precedente di questo registro.

### DA-009 — Application Shell

**Stato:** [D] Approvata, già presente nel registro.

**Decisione**

Il Preventivi Framework utilizza un’Application Shell composta da:

- Sidebar;
- Toolbar;
- Tabs;
- Workspace;
- StatusBar opzionale.

Tutti i moduli applicativi devono essere ospitati all’interno del Workspace.

L’Application Shell costituisce il layout standard del framework.

**Fonte:** versione precedente di questo registro.

### DA-011 — Layout Engine e UI Components

**Stato:** [D] Approvata, già presente nel registro.

**Decisione**

Il Preventivi Framework è suddiviso in due macro aree:

1. Layout Engine.
2. UI Components.

Il Layout Engine è responsabile esclusivamente dell’organizzazione dell’applicazione.

I Componenti UI sono responsabili esclusivamente della rappresentazione grafica.

Nessun componente UI può decidere il layout dell’applicazione.

**Fonte:** versione precedente di questo registro.

## 4. Decisioni già documentate da inserire nel registro

### DA-012 — Tecnologie del progetto

**Stato:** [D] Già documentata; identificativo proposto per il consolidamento.

**Decisione**

Preventivi.Web utilizza:

- ASP.NET Core;
- Razor Pages;
- SQL Server;
- ADO.NET;
- Bootstrap.

**Fonti**

- `README.md`, sezione Tecnologie.
- `AGENTS.md`, sezione 2.
- `docs/01-Architettura.md`, sezione 2.

**[C] Nota di delimitazione**

La versione .NET 10 è documentata come implementazione corrente. Non viene trasformata in un vincolo permanente attraverso questa decisione.

### DA-013 — Principi del Workspace e riutilizzabilità PFW

**Stato:** [D] Già documentata; identificativo proposto per il consolidamento.

**Decisione**

Il Workspace separa navigazione, layout, componenti grafici e logica applicativa.

I moduli forniscono dati e comportamenti, delegando al Workspace la costruzione dell’interfaccia utente.

L’Application Shell segue questi principi:

1. **Separazione delle responsabilità:** ogni componente svolge un solo compito.
2. **Componibilità:** ogni componente può contenere altri componenti.
3. **Riutilizzabilità:** il framework non contiene logiche di dominio.
4. **Coerenza:** ogni pagina utilizza lo stesso layout.
5. **Semplicità:** l’interfaccia privilegia leggibilità, velocità e chiarezza rispetto agli effetti grafici.

**Fonti**

- `docs/03-Workspace.md`, sezioni Scopo e Principi.
- `AGENTS.md`, sezioni 3 e 4.
- `docs/01-Architettura.md`, sezioni 5 e 11.

**Relazioni**

Integra DA-009 e DA-011 con i principi del Workspace. Non sostituisce né ridefinisce la composizione della shell o le responsabilità già registrate.

### DA-014 — Conservazione e organizzazione degli script SQL

**Stato:** [D] Già documentata; identificativo proposto per il consolidamento.

**Decisione**

Ogni modifica al database deve avere il relativo script SQL.

Nessuna modifica deve rimanere soltanto sul server SQL. Gli script devono essere conservati nel repository e versionati tramite Git.

Gli script devono essere idempotenti quando possibile.

L’organizzazione e l’ordine generale indicati dalla documentazione del database sono:

1. `00_Installazione`
2. `01_Tabelle`
3. `02_Viste`
4. `03_StoredProcedure`
5. `04_Funzioni`
6. `05_DatiIniziali`
7. `06_Aggiornamenti`

**Fonti**

- `database/README.md`.
- `AGENTS.md`, sezione 9.
- `docs/01-Architettura.md`, sezione 11.3.

**[C] Nota di delimitazione**

Questa decisione non attesta che lo schema sia già interamente riproducibile dagli script presenti.

**[P] Indicazione operativa già proposta**

Definire prerequisiti e sequenza dei singoli script. L’ordine delle categorie non equivale a un’autorizzazione a eseguire indiscriminatamente tutti i file.

### DA-015 — Parametri gestionali centralizzati

**Stato:** [D] Approvata esplicitamente e riportata in AGENTS; identificativo proposto per il consolidamento.

**Decisione**

`dbo.ParametriSistema` è la fonte centralizzata dei parametri gestionali.

Non aggiungere `DataUltimaModifica` e `UtenteUltimaModifica` a `dbo.ParametriSistema`.

**Fonti**

- `AGENTS.md`, sezione 8.
- `docs/01-Architettura.md`, sezione 7.

**[C] Nota di implementazione**

La documentazione architetturale descrive la lettura tramite `IParametriSistemaRepository` e `dbo.ParametriSistema_GetValore`.

Il parametro utilizzato per la root degli allegati è `PercorsoRootAllegati`.

Questi dettagli implementativi non costituiscono ulteriori decisioni sul modello generale dei parametri.

### DA-016 — Eliminazione definitiva degli allegati

**Stato:** [D] Approvata esplicitamente e riportata in AGENTS; identificativo proposto per il consolidamento.

**Decisione**

La gestione Allegati prevede:

- eliminazione fisica del file dallo storage;
- cancellazione definitiva del record da `dbo.Allegati`.

La decisione costituisce una deroga alla disattivazione logica.

**Fonti**

- `AGENTS.md`, sezione 7.
- `docs/01-Architettura.md`, sezione 8.4.

**[C] Nota di implementazione**

Il servizio corrente elimina prima il file e poi il record SQL. Questa sequenza è un comportamento implementato, non un’ulteriore decisione approvata sull’atomicità o sul recupero degli errori.

**[P] Ambiti ancora da definire**

Gestione dei fallimenti parziali e trattamento degli allegati collegati a entità eliminate nella gerarchia.

### DA-017 — Errori funzionali e gestione globale delle eccezioni

**Stato:** [D] Approvata esplicitamente e riportata in AGENTS; identificativo proposto per il consolidamento.

**Decisione**

Gli errori funzionali prevedibili devono essere intercettati nella UI e mostrati con messaggi comprensibili, senza Developer Exception Page o dettagli tecnici.

Le eccezioni impreviste restano gestite dal normale error handling e logging globale.

**Fonti**

- `AGENTS.md`, sezione 5.
- `docs/01-Architettura.md`, sezione 11.2.

**[C] Nota di implementazione**

La documentazione architetturale rileva validazioni e intercettazioni già presenti, ma una copertura non uniforme dei casi prevedibili.

**[P] Ambito ancora da definire**

Completare la classificazione dei casi funzionali e il relativo trattamento nella UI senza introdurre intercettazioni generiche che nascondano errori imprevisti.

### DA-018 — Prosecuzione esclusivamente sulla versione Web

**Stato:** [D] Approvata esplicitamente e riportata in AGENTS; identificativo proposto per il consolidamento.

**Decisione**

Proseguire esclusivamente sulla versione Web.

Non riprendere il frontend Access senza richiesta esplicita.

**Fonti**

- `AGENTS.md`, sezione 2.
- `docs/01-Architettura.md`, sezione 2.

### DA-019 — Continuità documentale e consultazione delle fonti

**Stato:** [D] Approvata esplicitamente e riportata in AGENTS; identificativo proposto per il consolidamento.

**Decisione**

Prima di modifiche architetturali o funzionali, consultare:

- `AGENTS.md`;
- il registro decisioni;
- la documentazione consolidata del repository.

Non presumere accesso automatico alle chat ChatGPT o Work.

**Fonti**

- `AGENTS.md`, sezione 1.
- `docs/01-Architettura.md`, sezione 1.

### DA-020 — Registrazione delle nuove decisioni

**Stato:** [D] Approvata esplicitamente e riportata in AGENTS; identificativo proposto per il consolidamento.

**Decisione**

Documentare le nuove decisioni approvate nel registro decisioni del repository, distinguendo:

- decisioni;
- implementazioni;
- proposte.

**Fonti**

- `AGENTS.md`, sezione 12.
- `docs/01-Architettura.md`, sezione 11.3.

**Relazioni**

DA-019 disciplina la consultazione delle fonti prima delle modifiche. DA-020 disciplina la registrazione delle approvazioni. Le due decisioni hanno responsabilità distinte.

### DA-021 — Baseline completa dello schema SQL

**Stato:** [D] Approvata esplicitamente.

**Data di approvazione:** 16 ottobre 2026.

**Fonte dell'approvazione:** conferma esplicita nella sessione Work dedicata
a TEC-002.

**Decisione**

Versionare una baseline dell'intero schema installato del database, comprese
le aree applicative non ancora operative o funzionalmente congelate.

La baseline esclude:

- dati operativi e dati iniziali;
- utenti, ruoli e permessi del database;
- credenziali e stringhe di connessione;
- backup e altri contenuti contenenti dati.

**Relazioni**

La decisione attua DA-014 per la riproducibilita dello schema e non modifica
lo stato funzionale dei moduli rappresentati nel database.

**Riscontri [C] al 16 ottobre 2026**

La baseline TEC-002 e stata estratta in sola lettura dallo schema installato
di `PreventiviProduzione`. L'inventario comprende 49 tabelle, 517 colonne,
75 chiavi esterne, 26 viste e 74 stored procedure. I controlli statici
confermano inoltre 48 chiavi primarie, 161 default, 20 check e 101 strutture
indicizzate.

La baseline non contiene `USE`, dati o riferimenti di connessione. Il 16
ottobre 2026 e stata installata su un database temporaneo vuoto: i conteggi
degli oggetti sono risultati conformi, il refresh di viste e procedure e
`DBCC CHECKDB` sono terminati senza errori. Il database temporaneo e stato
eliminato e non risultano database TEC-002 residui sul server.

### DA-022 — Regole obbligatorie dell'interfaccia Preventivi

**Stato:** [D] Approvata esplicitamente.

**Data di approvazione:** 16 ottobre 2026.

**Fonte dell'approvazione:** richiesta esplicita nella sessione Work.

**Ambito**

Questa decisione deve essere consultata obbligatoriamente prima di creare o
modificare qualsiasi elemento della parte grafica dell'applicazione.

**Decisione**

Tutte le maschere e le pagine devono:

1. utilizzare i componenti UI appositamente realizzati per il progetto;
2. seguire il framework CSS del progetto presente in `wwwroot`;
3. nascere con l'insieme dei campi gia completo rispetto alla funzione
   concordata;
4. evidenziare graficamente i campi di testo obbligatori o richiesti;
5. fornire, per i campi identificativi dove necessario, un menu a tendina di
   lookup collegato alla rispettiva tabella;
6. esporre, salvo diverso accordo, le azioni `Nuovo`, `Modifica` ed `Elimina`
   tramite i componenti UI del progetto;
7. utilizzare label definite esplicitamente, leggibili e coerenti con il
   linguaggio funzionale, senza ricavarle automaticamente dai nomi delle
   proprieta C# o delle colonne SQL.

Ogni modulo esistente o nuovo deve disporre nella dashboard di un
collegamento alla propria gestione. Il collegamento deve puntare a una
gestione realmente esistente e raggiungibile: collegamenti fittizi o
segnaposto non soddisfano la decisione.

E inoltre approvata la realizzazione di:

- una pagina capace di ricercare dinamicamente nelle diverse anagrafiche,
  fra cui Preventivi, Lavorazioni e Materiali, con filtri avanzati e risultati
  stampabili;
- report stampabili dei preventivi differenziati in base all'uso successivo,
  compresa almeno la stampa delle sole righe destinate al cliente e la stampa
  interna per sezioni comprendente l'intero preventivo.

**Relazioni**

La decisione integra Decisione 001, Decisione 003, DA-009, DA-011 e DA-013.
Non modifica la separazione tra componenti UI, layout e logica di dominio.

**Riscontri [C] al 16 ottobre 2026**

La registrazione di questa decisione non attesta che tutte le pagine
esistenti siano gia conformi, ne che la ricerca dinamica e i report siano gia
implementati. La conformita deve essere verificata negli interventi grafici
successivi; ricerca e reportistica restano funzionalita approvate da
realizzare e collaudare.

### DA-023 — Versionamento esplicito dello schema database

**Stato:** [D] Approvata esplicitamente.

**Data di approvazione:** 21 ottobre 2026.

**Fonte dell'approvazione:** richiesta esplicita nella sessione Work.

**Contesto**

Gli script SQL sono conservati e versionati nel repository, ma questo non
identifica automaticamente la versione effettivamente installata su ciascun
database.

**Decisione**

Il database installato deve esporre una versione esplicita dello schema. Ogni
aggiornamento strutturale o funzionale deve essere riconducibile a una versione
ordinata e verificabile, in modo da determinare quali aggiornamenti risultano
applicati e quali restano da eseguire.

**Relazioni**

La decisione integra DA-014 e DA-021. Non sostituisce l'obbligo di conservare
gli script SQL nel repository.

**Riscontri [C] al 21 ottobre 2026**

La ricognizione del repository non ha individuato un meccanismo generale che
registri nel database la versione installata dello schema. I nomi progressivi
degli script e le verifiche dei singoli interventi non costituiscono da soli
un registro di versione del database.

**Risoluzione dei punti aperti [D] al 26 ottobre 2026**

Le decisioni 239-245, registrate nella sezione 5.16, definiscono il meccanismo
tecnico, la versione iniziale, la numerazione e il controllo applicativo. Lo
script iniziale e stato applicato e il collaudo runtime e stato completato il
26 ottobre 2026. La decisione DA-023 non presenta quindi punti funzionali
aperti per la baseline TEC-012.

### DA-024 — Label funzionali leggibili

**Stato:** [D] Approvata esplicitamente.

**Data di approvazione:** 21 ottobre 2026.

**Fonte dell'approvazione:** richiesta esplicita nella sessione Work.

**Decisione**

Le label dei campi nelle maschere e nelle pagine devono essere definite
esplicitamente con testo leggibile e coerente con il linguaggio funzionale.
Non devono essere esposte label ottenute automaticamente dai nomi tecnici
delle proprieta C# o delle colonne SQL.

**Relazioni**

La decisione integra DA-022 ed e obbligatoria per ogni nuova pagina o modifica
grafica. Non autorizza una revisione indiscriminata di pagine estranee
all'intervento corrente.

**Riscontri [C] al 21 ottobre 2026**

La registrazione della decisione non attesta che tutte le pagine esistenti
siano gia conformi. La conformita delle label deve essere verificata negli
interventi grafici successivi.

### DA-025 — Applicazione Android Preventivi Mobile

**Stato:** [D] Approvata esplicitamente per obiettivi, ambito della prima fase
e requisiti di utilizzo. Le scelte tecniche indicate nei punti aperti restano
[P].

**Data di approvazione:** 21 ottobre 2026.

**Fonte dell'approvazione:** richiesta esplicita nella sessione Work.

**Obiettivo**

Realizzare un'applicazione Android, denominata `Preventivi Mobile`, che renda
consultabili da qualsiasi luogo i dati gestiti dal sistema Preventivi.

**Prima fase [D]**

La prima fase e esclusivamente di consultazione e deve comprendere:

1. ricerca dei preventivi mediante filtri avanzati;
2. consultazione della testata e dei dettagli dei preventivi;
3. ricerca e consultazione dei clienti;
4. ricerca e consultazione delle tabelle anagrafiche piu importanti;
5. interfaccia ordinata, leggibile e progettata per una navigazione semplice
   su dispositivo mobile;
6. predisposizione architetturale delle future operazioni di inserimento,
   modifica ed eliminazione, senza renderle disponibili nella prima fase;
7. possibilita di predisporre e inviare preventivi e richieste tramite le
   applicazioni email disponibili sul dispositivo.

La selezione del preventivo o della richiesta deve condurre ai relativi
dettagli senza richiedere percorsi di navigazione complessi. Filtri, elenchi e
dettagli devono essere progettati specificamente per schermi mobili e non come
semplice riproduzione delle pagine desktop.

**Evoluzione successiva [D]**

Le operazioni di inserimento, modifica ed eliminazione sono previste come
possibile evoluzione. La loro predisposizione non ne autorizza
l'implementazione o l'attivazione finche non saranno approvati regole
funzionali, autorizzazioni, validazioni e controlli di concorrenza.

**Vincoli e punti aperti [P]**

- definire un'API HTTPS autenticata tra l'applicazione mobile e il sistema
  Preventivi, evitando l'esposizione diretta di SQL Server su Internet;
- definire autenticazione, ruoli, autorizzazioni, audit, scadenza delle
  sessioni e protezione dei dati memorizzati sul dispositivo;
- scegliere la tecnologia di sviluppo Android e stabilire se prevedere anche
  una futura versione iOS;
- identificare con un elenco approvato le tabelle anagrafiche comprese nella
  prima fase;
- definire filtri, ordinamenti, paginazione e limiti dei risultati per ogni
  area consultabile;
- definire se sia richiesta consultazione offline e, in caso affermativo,
  quali dati possano essere memorizzati localmente e per quanto tempo;
- verificare la generazione o il recupero del documento da allegare all'email;
- utilizzare preferibilmente il selettore di condivisione o composizione email
  di Android, lasciando all'applicazione email scelta dall'utente la selezione
  dell'account mittente. L'eventuale enumerazione diretta degli account del
  dispositivo richiede una verifica tecnica e di riservatezza dedicata.

**Relazioni**

La prima fase non modifica il database e non sostituisce Preventivi.Web. Il
database rimane la fonte dati del sistema; il canale tecnico di accesso remoto
deve essere approvato prima dell'implementazione. Le regole di DA-017 si
applicano alla gestione degli errori, mentre DA-022 e DA-024 costituiscono il
riferimento di coerenza grafica e leggibilita, adattato all'esperienza mobile.

**Riscontri [C] al 21 ottobre 2026**

La registrazione della decisione non attesta l'esistenza dell'applicazione,
di un'API mobile o di servizi esposti da remoto. Non e stata ancora eseguita
una verifica dell'infrastruttura, della sicurezza di rete o dei requisiti di
pubblicazione Android.

## 5. Riscontri e chiarimenti aperti

Questa sezione non aggiunge decisioni approvate.

### 5.1 Razor Partial, ViewComponent e TagHelper

**[C]** La documentazione architetturale descrive la coesistenza di Partial, ViewComponent e TagHelper.

La Decisione 001 indica Razor Partial come componente base, senza dichiararne l’esclusività. La coesistenza non costituisce quindi, da sola, una contraddizione formale.

**[P]** Chiarire i criteri di scelta e l’eventuale consolidamento dei componenti equivalenti.

### 5.2 Lingua dei Model e prefisso CSS

**[C]** Le decisioni storiche prescrivono Model in italiano e prefisso `pfw-`. L’architettura documenta nomi UI inglesi e classi personalizzate `app-*` e `workspace-*`.

Sono scostamenti dell’implementazione; non risultano deroghe approvate nel registro.

**[P]** Chiarire l’ambito delle convenzioni e le eventuali eccezioni per componenti tecnici, codice preesistente e librerie esterne. Non modificare implicitamente il significato delle decisioni storiche.

### 5.3 Application Shell prevista e composizione attuale

**[C]** DA-009 descrive la shell standard prevista. La documentazione architetturale rileva una composizione attuale non integralmente basata sui Partial PFW.

L’attuazione parziale non annulla la decisione.

**[P]** Definire gli interventi di allineamento senza considerare completata la shell prevista.

### 5.4 Parametri e configurazione dello storage

**[C]** L’architettura documenta l’uso di `PercorsoRootAllegati` e la presenza residua di `StorageOptions.ArchivioAllegati`.

La centralizzazione dei parametri gestionali è già decisa. Il consolidamento dei residui tecnici resta distinto.

**[P]** Chiarire il destino della configurazione residua e il confine fra configurazione tecnica di avvio e parametri gestionali. Non introdurre fallback impliciti.

### 5.5 Eliminazione fisica e disattivazione logica

**[D]** DA-016 disciplina specificamente gli allegati.

**[C]** L’architettura descrive comportamenti diversi per altre entità, fra cui disattivazione delle varianti ed eliminazione fisica di elementi della gerarchia.

Non risulta documentata una decisione generale che imponga la disattivazione logica a tutte le entità.

**[P]** Formalizzare separatamente le regole delle altre entità, le cancellazioni collegate e il trattamento degli allegati. Non estendere automaticamente la deroga.

### 5.6 Copertura della gestione errori

**[C]** L’architettura rileva casi prevedibili non ancora tradotti uniformemente nella UI e una pagina diagnostica `TestDb` che espone il messaggio dell’eccezione.

Questi riscontri rappresentano aspetti da verificare rispetto a DA-017, non deroghe approvate.

**[P]** Chiarire trattamento e accessibilità delle pagine diagnostiche e completare la gestione degli errori funzionali.

### 5.7 Completezza degli script SQL

**[C]** `database/README.md` dichiara che la cartella contiene l’intero schema SQL.

**[C]** `docs/01-Architettura.md`, sezione 12.1, documenta invece l’assenza di istruzioni `CREATE TABLE` negli script `.sql` tracciati. La dichiarazione di completezza non è quindi supportata dalla ricognizione documentata.

**[C]** Tutte le 35 procedure richiamate da `PreventivoRepository` risultano definite negli script versionati; molte sono raccolte in `Preventivi_Schede_Workspace.sql`.

La copertura delle procedure non equivaleva alla disponibilità dello schema completo per un’installazione da zero.

**[C]** Al 16 ottobre 2026, TEC-002 ha aggiunto la baseline completa dello
schema installato e ha allineato le istruzioni di installazione. La
completezza inventariale e l'esecuzione della baseline su un database vuoto
sono state verificate con esito positivo.

### 5.8 Riferimenti storici nei documenti

**[C]** `AGENTS.md` indica che `docs/01-Architettura.md` era vuoto alla propria baseline. Il documento è stato successivamente compilato con DOC-02.

È un riferimento storico, non una dichiarazione sullo stato attuale.

**[C]** Analogamente, il documento di architettura descrive il registro precedente a questo consolidamento. Il riferimento alla baseline permette di distinguere lo stato storico dagli aggiornamenti successivi.

**[P]** Mantenere esplicito il riferimento temporale quando si aggiornano questi documenti.

### 5.9 Decisioni funzionali TEC-009

**Classificazione:** [D].

**Stato:** approvate.

**Data di approvazione:** 16 ottobre 2026.

**Fonte dell’approvazione:** conferme esplicite nella sessione Work dedicata a TEC-009.

Le decisioni approvate per il ricalcolo economico sono:

- **164:** `QuantitaCalcolata` del componente rappresenta il fabbisogno di riferimento;
- **165:** `Quantita` di materiali e lavorazioni rappresenta la quantità operativa totale ed è modificabile;
- **166:** la quantità operativa non viene moltiplicata nuovamente per `QuantitaCalcolata`;
- **167:** eventuali quantità unitarie e totali future devono utilizzare campi distinti, senza reinterpretare il campo storico;
- **168:** creazione ed eliminazione di materiali e lavorazioni ricalcolano atomicamente riga, variante e testata;
- **169:** le righe libere devono essere riconciliate prima del ricalcolo e conservano il costo unitario libero;
- **170:** ogni riga utilizza il proprio `MarkupPerc`; il markup di testata è soltanto il valore predefinito iniziale;
- **171:** la testata comprende le righe comuni e le righe della sola variante attiva selezionata; senza variante selezionata comprende soltanto le righe comuni;
- **172:** una riga libera non può contenere componenti, materiali o lavorazioni;
- **173:** `TotaleCosti` è sempre calcolato: per le righe strutturate deriva da materiali e lavorazioni, per le righe libere da quantità per costo unitario libero;
- **174:** la selezione di una variante sostituisce atomicamente la precedente; è ammessa l’assenza di una variante selezionata.

**Riscontri [C] al 16 ottobre 2026**

Gli script TEC-009 da `01` a `07` e le modifiche applicative collegate sono stati preparati localmente. Gli script dal `02` al `07` risultano applicati e verificati sul database `PreventiviProduzione`; la diagnostica finale non rileva ambiguità bloccanti e conferma l’allineamento dei totali memorizzati.

### 5.10 Decisioni TEC-004 e TEC-011 — Sicurezza e configurazione storage allegati

**Classificazione:** [D].

**Stato:** approvate.

**Data di approvazione:** 16 ottobre 2026.

**Fonte dell'approvazione:** conferma esplicita nella sessione Work dedicata
a TEC-004 e TEC-011.

Le decisioni approvate sono:

- **175:** le sole chiavi di entita consentite per gli allegati sono
  `Clienti`, `Preventivi`, `PreventiviRigheComponenti`,
  `PreventiviRigheMateriali` e `PreventiviRigheLavorazioni`; la whitelist e
  centralizzata e il confronto e esatto;
- **176:** la root dello storage deve essere un percorso assoluto; ogni
  percorso canonico costruito deve rimanere al suo interno;
- **177:** percorsi relativi e nomi dei file archiviati non possono essere
  assoluti, contenere `..` o segmenti di directory impropri;
- **178:** salvataggio, apertura ed eliminazione rifiutano i percorsi non
  validi prima di qualsiasi operazione sul filesystem, senza fallback;
- **179:** root mancante o non valida e metadati di percorso non validi
  producono errori dedicati e prevedibili; l'errore tecnico viene registrato,
  mentre l'interfaccia non espone percorsi fisici;
- **180:** la validazione e applicata sia all'ingresso Web sia nello storage
  come difesa in profondita. La verifica dell'esistenza e dell'autorizzazione
  di `IdEntita` resta nell'ambito di TEC-005;
- **181:** viene introdotto il primo progetto di test automatici, limitato in
  questa fase alla sicurezza dei percorsi dello storage allegati.

**Riscontri [C] al 16 ottobre 2026**

L'implementazione e i test relativi a queste decisioni sono presenti
localmente. La suite mirata dello storage allegati ha superato 14 test su 14;
non sono state apportate modifiche al database.

### 5.11 Decisioni TEC-005 — Autenticazione e autorizzazione

**Classificazione:** [D].

**Stato:** approvate.

**Data di approvazione:** 16 ottobre 2026.

**Fonte dell'approvazione:** conferma esplicita nella sessione Work dedicata
a TEC-005.

Le decisioni approvate sono:

- **182:** utilizzare `UtentiApplicazione`, `RuoliApplicazione` e
  `UtentiRuoli` come fonte dell'identita, senza aggiungere lo schema ASP.NET
  Identity;
- **183:** memorizzare le password esclusivamente tramite il password hasher
  ASP.NET Core e mai in testo in chiaro;
- **184:** utilizzare autenticazione cookie e negare per impostazione
  predefinita l'accesso anonimo, salvo Login ed Error;
- **185:** caricare soltanto ruoli attivi di utenti attivi; il ruolo `ADMIN`
  dispone dell'accesso applicativo completo;
- **186:** mantenere una mappatura esplicita fra i nomi storici Access e i
  moduli Web; un permesso assente nega l'accesso, salvo `ADMIN`;
- **187:** applicare l'autorizzazione ai PageModel e agli handler, comprese le
  operazioni dirette sugli allegati, senza affidarsi al solo menu;
- **188:** utilizzare un cookie non persistente, con scadenza mobile di dodici
  ore e chiusura alla chiusura del browser;
- **189:** rendere `Dev` e `TestDb` accessibili soltanto in Development e al
  ruolo `ADMIN`, senza mostrare errori tecnici nella UI;
- **190:** inizializzare la prima password amministrativa tramite comando
  locale interattivo, senza segreti nei file o nella cronologia dei comandi;
- **191:** rimuovere le credenziali SQL dal repository, ruotare la credenziale
  esposta e utilizzare configurazione esterna con un account applicativo a
  privilegi minimi;
- **192:** verificare automaticamente password, cookie, ruoli, permessi e
  protezione delle operazioni.

**Riscontri [C] al 16 ottobre 2026**

L'implementazione applicativa e presente localmente. Sono stati aggiunti
login, logout, cookie di sessione, policy per modulo, protezione degli
allegati, restrizioni per le pagine diagnostiche e comando di inizializzazione
della password amministrativa. La connessione di sviluppo e stata trasferita
nel Secret Store locale e il file versionato non contiene piu la credenziale.

I 16 test automatici della sicurezza Web e i 14 test dello storage allegati
sono terminati senza errori. Nel browser e stata verificata la pagina Login e
il reindirizzamento anonimo dalla dashboard.

Le due procedure TEC-005 e lo script per l'account SQL a privilegi minimi sono
soltanto preparati nel repository: non sono stati applicati al database. La
password amministrativa non e stata inizializzata, l'account SQL dedicato non
e stato creato e la precedente credenziale SQL non e stata ruotata.

### 5.12 Decisioni TEC-006 — Compensazione fra storage e database

**Classificazione:** [D].

**Stato:** approvate.

**Data di approvazione:** 19 ottobre 2026.

**Fonte dell'approvazione:** conferma esplicita nella sessione Work dedicata
a TEC-006.

Le decisioni approvate sono:

- **193:** creazione e cancellazione degli allegati sono coordinate
  dall'Application Service;
- **194:** la creazione del file temporaneo e compresa nel blocco di pulizia;
- **195:** se l'inserimento SQL fallisce, il file gia archiviato viene
  eliminato come compensazione;
- **196:** durante l'eliminazione il file viene prima spostato in una cartella
  di quarantena interna alla root, quindi il record SQL viene eliminato e il
  file viene cancellato definitivamente;
- **197:** se l'eliminazione SQL fallisce, il file viene ripristinato dalla
  quarantena;
- **198:** i fallimenti delle compensazioni sono registrati come critici senza
  esporre percorsi fisici nell'interfaccia;
- **199:** i passaggi intermedi e i relativi errori sono verificati mediante
  test automatici con fallimenti simulati.

**Riscontri [C] al 19 ottobre 2026**

L'Application Service coordina upload, repository e quarantena. Lo storage
rimuove i file parziali in caso di copia non completata; dopo la prima modifica
al filesystem, completamento e compensazioni non dipendono piu
dall'annullamento della richiesta HTTP. La UI mantiene messaggi funzionali e
non espone i percorsi dello storage.

La suite completa ha superato 23 test Data e 18 test Web. Non sono state
necessarie modifiche al database. TEC-007 resta distinta e disciplina le
future cancellazioni degli allegati collegate alla gerarchia del preventivo.

### 5.13 Decisioni TEC-007 — Cancellazioni della gerarchia e allegati

**Classificazione:** [D].

**Stato:** approvate.

**Data di approvazione:** 20 ottobre 2026.

**Fonte dell'approvazione:** conferma esplicita nella sessione Work dedicata
a TEC-007.

Le decisioni approvate sono:

- **200:** eliminare fisicamente gli allegati quando viene eliminata
  fisicamente l'entita proprietaria;
- **201:** eliminando un materiale o una lavorazione vengono eliminati i
  rispettivi allegati;
- **202:** eliminando un componente foglia vengono eliminati i suoi allegati
  e quelli dei suoi materiali e lavorazioni;
- **203:** un componente con figli non viene eliminato; l'utente deve prima
  rimuovere i figli, mantenendo la protezione attuale;
- **204:** eliminando una riga vengono eliminati gli allegati di tutti i
  componenti, materiali e lavorazioni contenuti;
- **205:** la disattivazione di una variante conserva righe e allegati;
- **206:** i file interessati vengono spostati insieme in quarantena; una
  sola transazione SQL elimina record `Allegati`, entita e ricalcola i
  totali;
- **207:** se la transazione SQL fallisce, tutti i file vengono ripristinati;
  se anche un solo file non puo essere messo in quarantena, l'operazione
  viene annullata prima di modificare il database;
- **208:** un file gia mancante non blocca la pulizia del relativo record SQL
  e l'anomalia viene registrata; un fallimento della pulizia finale della
  quarantena viene registrato come critico;
- **209:** la transazione verifica che l'elenco degli allegati non sia
  cambiato nel frattempo e, in caso di modifica concorrente, annulla la
  cancellazione;
- **210:** il comportamento viene coperto da test automatici per successo,
  rollback, file mancante, errore storage e modifica concorrente.

**Riscontri [C] al 21 ottobre 2026**

TEC-006 fornisce la quarantena e la compensazione per il singolo allegato.
Nel repository sono stati predisposti il coordinamento applicativo dei gruppi
di file, le eliminazioni di riga, componente, materiale e lavorazione, il
controllo concorrente dell'elenco allegati e lo script SQL transazionale
`TEC-007_01_Eliminazioni_Gerarchia_Allegati.sql`.

La compilazione della soluzione e completata con zero errori; risultano
superati 28 test Data e 26 test Web, inclusi i casi TEC-007 di successo,
rollback SQL, file mancante, errore storage e modifica concorrente.

Il 20 ottobre 2026 l'utente ha confermato l'applicazione senza errori dello
script al database di test e l'esito positivo delle prove runtime relative a:
eliminazione di materiale con allegato, lavorazione con allegato, componente
foglia con contenuti e allegati, rifiuto dell'eliminazione di un componente
con figli ed eliminazione completa di una riga strutturata con aggiornamento
dei totali. Le prove runtime attestano il percorso funzionale ordinario; i
casi di errore e concorrenza restano coperti dai test automatici e non da
simulazioni manuali sul database.

### 5.14 Decisioni TEC-008 — Creazione del preventivo

**Classificazione:** [D].

**Stato:** approvate.

**Data di approvazione:** 20 ottobre 2026.

**Fonte dell'approvazione:** conferma esplicita nella sessione Work dedicata
alla prosecuzione della gestione Preventivi.

Le decisioni approvate sono:

- **211:** la creazione del preventivo supporta le origini Libero, Richiesta
  cliente e Modello preventivo;
- **212:** il numero e progressivo per anno ed e assegnato automaticamente in
  modo concorrente e transazionale;
- **213:** la data viene proposta con il giorno corrente ed e modificabile;
- **214:** lo stato iniziale e sempre `Bozza`;
- **215:** il cliente e obbligatorio per l'origine Libero; per Richiesta e
  Modello viene proposto dai dati di origine;
- **216:** la maschera iniziale comprende cliente, oggetto, note e markup
  predefinito, oltre a data e origine;
- **217:** dopo il salvataggio viene aperto il dettaglio del nuovo preventivo;
- **218:** le modifiche al database sono distribuite mediante script SQL
  versionato e applicate prima della prova runtime;
- **219:** l'eliminazione dell'intero preventivo resta un intervento separato,
  da definire rispetto a richieste, varianti, righe e allegati.
- **220:** nella creazione da Richiesta cliente il cliente viene ereditato
  dalla richiesta e non e sostituibile; se e assente o non attivo, la
  creazione viene bloccata con un messaggio esplicito.
- **221:** nella creazione da Modello preventivo, cliente, oggetto e note del
  modello sono valori iniziali modificabili prima del salvataggio;
- **222:** dal modello vengono copiate esclusivamente le righe presenti in
  `ModelliPreventivoRighe`; componenti, materiali e lavorazioni non vengono
  copiati dal modello attuale;
- **223:** il preventivo creato conserva il collegamento al modello di origine,
  ma le successive modifiche del modello non aggiornano il preventivo gia
  creato;
- **224:** nella creazione sono selezionabili soltanto modelli attivi e
  l'eventuale cliente associato al preventivo deve risultare attivo al momento
  del salvataggio;
- **225:** la gestione completa dei modelli preventivo costituisce un
  intervento separato. Il collaudo conclusivo di TEC-008 deve utilizzare un
  modello reale proveniente dal flusso di gestione o importazione oppure uno
  script di prova controllato.
- **226:** ogni riga di un modello preventivo deve memorizzare esplicitamente
  il proprio `IdTipoRiga`;
- **227:** `ModelliPreventivoRighe.IdTipoRiga` deve essere protetto da una
  chiave esterna verso `TipiRigaPreventivo.IdTipoRiga`;
- **228:** la migrazione delle righe modello esistenti puo assegnare
  automaticamente il tipo soltanto quando questo e determinabile senza
  ambiguita. In presenza di piu tipi compatibili, lo script deve interrompersi
  e segnalare le righe da classificare;
- **229:** la creazione da modello deve copiare e validare il tipo registrato
  nella riga modello, senza selezionare automaticamente il primo tipo riga
  compatibile.

**Riscontri [C] al 20 ottobre 2026**

Nel repository sono stati predisposti la pagina di creazione, i lookup di
clienti, richieste e modelli, il collegamento dall'elenco e lo script
transazionale `TEC-008_01_Creazione_Preventivo.sql`. La compilazione della
soluzione e completata con zero errori e le suite di regressione hanno
superato 28 test Data e 26 test Web.

Il 20 ottobre 2026 l'utente ha confermato l'applicazione dello script al
database di test senza errori. La prova runtime ha verificato l'apertura della
pagina, le origini Libero, Richiesta cliente e Modello preventivo, i relativi
lookup e la creazione libera del preventivo `2026-00002`: stato iniziale
Bozza, data corrente, cliente TECNOCED, markup predefinito 60%, totali iniziali
a zero e reindirizzamento al dettaglio. La creazione da modello preventivo non
risulta ancora collaudata con salvataggio effettivo; nel database di test non
erano disponibili modelli selezionabili.

Nella stessa data l'utente ha approvato la decisione 220 e ha confermato
l'applicazione senza errori dello script incrementale
`TEC-008_02_Vincolo_Cliente_Richiesta.sql`. Il collaudo browser sulla richiesta
`2026-00001` ha verificato il caso negativo: il cliente inattivo `TEST` viene
mostrato in sola lettura, l'oggetto viene proposto, compare il messaggio
esplicito e l'azione Salva risulta disabilitata.

Il 21 ottobre 2026 il controllo applicativo e stato allineato all'elenco dei
clienti attivi caricato dalla stessa connessione. Il collaudo positivo ha
creato il preventivo `2026-00003` dalla richiesta `2026-00001`, con stato
iniziale Bozza, cliente `Cliente Test S.r.l.`, oggetto e markup proposti,
collegamento alla richiesta e reindirizzamento al dettaglio. La richiesta e
stata aggiornata allo stato `Preventivata`. Il rifiuto runtime della stored
procedure contro dati alterati non risulta collaudato mediante una chiamata
diretta.

Nella stessa data l'utente ha approvato le decisioni 221-225 relative alla
creazione da Modello preventivo. La loro registrazione non costituisce prova
del flusso runtime: il salvataggio da modello resta da collaudare con un
modello attivo e con righe reali o predisposte mediante uno script controllato.

La ricognizione successiva ha rilevato che `ModelliPreventivoRighe` non
memorizza attualmente `IdTipoRiga` e che la procedura TEC-008 sceglie il primo
tipo attivo compatibile in base alla sola presenza dell'articolo. Il 21 ottobre
2026 l'utente ha quindi approvato le decisioni 226-229.

Nel repository e stato predisposto lo script
`TEC-008_03_Tipo_Riga_Modelli.sql`: aggiunge la colonna, migra solo le righe
classificabili senza ambiguita, applica `NOT NULL` e chiave esterna e sostituisce
il fallback `TOP (1)` con la copia del tipo registrato. Il 21 ottobre 2026
l'utente ha confermato l'esecuzione dello script sul database senza errori. Il
flusso da modello non e ancora collaudato a runtime.

La successiva ricognizione dei tipi riga reali ha verificato che soltanto
`ART` ha `RigaArticolo = 1`, mentre `MostraArticolo = 1` e presente anche sui
tipi liberi. Sono stati quindi predisposti gli script incrementali
`MB-02_05_Regole_Riga_Articolo.sql` e
`TEC-008_04_Regole_Riga_Articolo_Modelli.sql`, che usano `RigaArticolo` come
discriminante senza modificare la configurazione esistente. Per il collaudo,
in assenza di modelli reali, e stato inoltre predisposto
`TEC-008_05_Modello_Collaudo_Articolo.sql`, basato sul tipo `ART` e
sull'articolo attivo `GAB.01.001` indicati dall'utente. Il 23 ottobre 2026
l'utente ha confermato l'esecuzione senza errori di tutti e tre gli script; il
successivo collaudo runtime e stato superato. Sono stati verificati il
passaggio tra riga Articolo e Materiale libero, la compilazione o lo
svuotamento della descrizione, l'obbligatorieta coerente del costo libero e la
creazione del preventivo dal modello controllato `TEST-TEC008-ART` con tipo
`ART` e articolo `GAB.01.001`.

### 5.15 Decisioni TEC-010 — Gestione modelli preventivo

**Classificazione:** [D].

**Stato:** approvate.

**Data di approvazione:** 23 ottobre 2026.

**Fonte dell'approvazione:** conferma esplicita nella sessione Work dedicata
alla prosecuzione successiva a TEC-008.

Le decisioni approvate sono:

- **230:** creare il modulo Web `Modelli preventivo`, protetto dal permesso
  applicativo dei Preventivi;
- **231:** l'elenco espone ricerca e filtri per codice, descrizione, cliente e
  stato;
- **232:** la testata gestisce codice univoco, descrizione obbligatoria,
  cliente facoltativo, oggetto, note e stato;
- **233:** le righe dispongono delle azioni `Nuovo`, `Modifica` ed `Elimina` e
  applicano le regole dinamiche gia approvate per le righe preventivo;
- **234:** l'eliminazione di un modello e logica mediante disattivazione, in
  modo da conservare la tracciabilita dei preventivi che lo hanno utilizzato;
- **235:** un modello disattivato puo essere riattivato;
- **236:** una singola riga modello puo essere eliminata fisicamente previa
  conferma, poiche i preventivi gia creati ne conservano una copia autonoma;
- **237:** il modulo deve essere raggiungibile mediante collegamenti reali dal
  menu e dalla dashboard;
- **238:** componenti, materiali e lavorazioni non fanno parte di TEC-010: il
  modello corrente contiene e trasferisce esclusivamente le righe definite in
  `ModelliPreventivoRighe`.

**Riscontri [C] al 23 ottobre 2026**

Prima dell'implementazione risultano presenti le tabelle
`ModelliPreventivo` e `ModelliPreventivoRighe`, i relativi vincoli nella
baseline TEC-002, il tipo riga esplicito introdotto da TEC-008 e il solo lookup
dei modelli attivi usato nella creazione del preventivo. Non risultano pagine
Web o operazioni repository dedicate alla gestione completa dei modelli.

Nel repository sono ora predisposti il contratto e il repository dedicati, le
pagine di elenco, creazione, modifica, disattivazione e riattivazione, la
gestione completa delle righe, i collegamenti da menu e dashboard e lo script
`TEC-010_01_Gestione_Modelli_Preventivo.sql`. Lo script ha superato il
controllo sintattico ScriptDom.

Il 23 ottobre 2026 lo script e stato applicato a `PreventiviProduzione` dopo
una diagnostica senza riferimenti orfani. La verifica successiva ha confermato
10 procedure TEC-010 installate e i 5 vincoli richiesti attivi e affidabili.
La soluzione compila con zero errori; hanno superato la verifica 28 test Data
e 30 test Web, inclusi quattro test di validazione dei form TEC-010.

Il collaudo runtime ha verificato elenco e ricerca, creazione e modifica della
testata, compilazione del cliente e dei valori proposti, inserimento di una
riga Articolo con descrizione automatica e modello ciclo, inserimento e
modifica di una riga Materiale libero e la relativa conferma di eliminazione.
L'eliminazione della riga di prova e la disattivazione e riattivazione del
modello sono state verificate direttamente mediante le procedure TEC-010.
La creazione da modello e stata infine eseguita in una transazione di collaudo:
testata, collegamento al modello, cliente, stato Bozza e riga Articolo sono
risultati corretti; il rollback finale ha confermato l'assenza di preventivi
residui. TEC-010 risulta quindi chiusa per l'ambito approvato dalle decisioni
230-238.

### 5.16 Decisioni TEC-012 — Versionamento database

**Classificazione:** [D].

**Stato:** approvate.

**Data di approvazione:** 26 ottobre 2026.

**Fonte dell'approvazione:** conferma esplicita nella sessione Work.

Le decisioni approvate sono:

- **239:** introdurre l'intervento TEC-012 per il versionamento esplicito dello
  schema database;
- **240:** usare il registro append-only `dbo.VersioniSchema`, nel quale ogni
  aggiornamento applicato conserva versione, codice intervento, script,
  descrizione, data, operatore e impronta SHA-256;
- **241:** usare una versione numerica nel formato `AAAAMMGGNN`, con baseline
  iniziale `2026102601`;
- **242:** lo script iniziale registra la baseline soltanto dopo aver verificato
  la presenza degli oggetti applicativi richiesti fino a TEC-010;
- **243:** ogni futuro aggiornamento database deve essere transazionale,
  incrementare la versione e registrare codice, script, descrizione, data,
  operatore e impronta SHA-256;
- **244:** l'applicazione verifica la versione in sola lettura e non esegue
  automaticamente script o migrazioni;
- **245:** database non disponibile, registro assente o versione diversa da
  quella supportata bloccano le funzioni operative e mostrano una pagina di
  manutenzione leggibile, conservando il dettaglio tecnico nei log.

**Riscontri [C] al 26 ottobre 2026**

Nel repository sono predisposti lo script incrementale
`TEC-012_01_Versionamento_Database.sql`, il contratto e il verificatore della
versione, il controllo di avvio, il middleware di blocco e la pagina di
manutenzione. Lo script verifica gli oggetti rappresentativi richiesti fino a
TEC-010, crea il registro append-only e la procedura di lettura della versione
corrente, quindi registra la baseline `2026102601` con la relativa impronta.

Lo script ha superato il controllo sintattico ScriptDom e la verifica
dell'impronta SHA-256 dichiarata. La soluzione compila con zero errori; sono
stati superati 28 test Data e 36 test Web. Prima dell'applicazione dello script,
il collaudo runtime ha confermato il riconoscimento dello stato
`NonInizializzato`, il redirect da `/Preventivi` a `/Sistema/Database` e la
pagina di manutenzione HTTP 200 con versione richiesta `2026102601` e versione
installata non rilevata.

Il 26 ottobre 2026 lo script e stato applicato senza errori al database di
test. La verifica successiva ha confermato la baseline `2026102601`, il codice
`TEC-012-BASELINE`, il nome e l'impronta dello script, la procedura
`dbo.Sistema_VersioneSchema_Corrente` e il trigger append-only attivo come
`INSTEAD OF UPDATE, DELETE`.

Il collaudo applicativo post-installazione ha avviato Preventivi.Web senza
segnalazioni di incompatibilita. La richiesta a `/Preventivi` e tornata al
normale flusso di autenticazione, con redirect a `/Account/Login`, invece della
pagina di manutenzione. TEC-012 risulta quindi chiusa per l'ambito approvato
dalle decisioni 239-245.

### 5.17 Decisioni TEC-013 — Gestione Richieste Clienti

**Classificazione:** [D].

**Stato:** approvate, installate e collaudate.

**Data di approvazione:** 26 ottobre 2026.

**Fonte dell'approvazione:** conferme esplicite, in quattro pacchetti da cinque
decisioni, nella sessione Work.

Le decisioni approvate sono:

- **246:** sostituire la pagina dimostrativa con le pagine operative `Elenco`,
  `Nuova`, `Dettaglio` e `Modifica`;
- **247:** usare dati reali e filtri combinabili per testo libero, cliente,
  stato, priorita, interesse e intervallo di scadenza;
- **248:** assegnare il numero progressivo annuale nella stessa transazione
  SQL dell'inserimento, con protezione dalla concorrenza;
- **249:** richiedere un cliente attivo alla creazione e per ogni cambio di
  cliente, conservando la leggibilita del cliente corrente se disattivato;
- **250:** valorizzare `DataAttivazione` al primo avanzamento e
  `DataChiusura` per gli stati finali `Confermata`, `Persa` e `Annullata`, che
  non possono essere riaperti senza una nuova decisione;
- **251:** non eliminare fisicamente le richieste; l'azione approvata e
  `Annulla richiesta`, con conferma e conservazione di collegamenti, allegati
  e storico;
- **252:** mostrare nel dettaglio tutti i campi e i preventivi e le
  campionature collegati, usando collegamenti solo verso pagine operative;
- **253:** consentire dal dettaglio la creazione di piu preventivi con
  richiesta, cliente e oggetto preselezionati;
- **254:** estendere MB-01 con la chiave allegato `RichiesteClienti` e le
  operazioni esistenti di inserimento, apertura, download ed eliminazione;
- **255:** usare `rowversion` per modifica e annullamento, mostrando un
  messaggio leggibile in caso di conflitto concorrente;
- **256:** alimentare la dashboard con conteggi e alert reali per richieste
  urgenti, scadute o in scadenza;
- **257:** proteggere pagine e operazioni con il permesso applicativo
  `frmRichiesteClientiElenco`, verificato sul server;
- **258:** distribuire TEC-013 mediante uno script transazionale che porta il
  database da `2026102601` a `2026102602` e registra l'intervento in
  `dbo.VersioniSchema`;
- **259:** coprire validazione, servizi, concorrenza, annullamento,
  autorizzazioni e collegamenti con test automatici e completare un collaudo
  runtime comprensivo di richiesta e preventivo collegato;
- **260:** applicare PFW e DA-022/DA-024; data, cliente, oggetto, stato e
  priorita sono obbligatori, mentre probabilita 0-100, descrizione, interesse,
  scadenza e note sono facoltativi; le date operative non sono modificabili
  manualmente;
- **261:** mantenere il flusso UI -> Application Service -> Repository ->
  Database tramite `IRichiestaClienteApplicationService`;
- **262:** rendere il cliente immutabile dopo il collegamento del primo
  preventivo o della prima campionatura;
- **263:** consentire la creazione di preventivi soltanto negli stati `Nuova`,
  `In Valutazione`, `Da Preventivare` e `Preventivata`; una richiesta sospesa
  deve essere prima riattivata e gli stati finali non ammettono nuove
  operazioni;
- **264:** rendere stampabili elenco filtrato e dettaglio, nascondendo i
  controlli operativi in stampa;
- **265:** registrare utente di creazione, utente di ultima modifica,
  `DataCreazione` e `DataModifica`; cambi stato, annullamento e creazione del
  preventivo aggiornano l'audit con l'utente autenticato.

Estensione approvata il 27 ottobre 2026:

- **266:** conservare nel database la richiesta annullata con numero,
  allegati e documenti collegati;
- **267:** escludere le richieste annullate dalle attivita operative e dagli
  alert ordinari;
- **268:** aggiungere nel dettaglio il comando dedicato `Riattiva richiesta`,
  separato dalla normale modifica e protetto da conferma esplicita;
- **269:** riportare la richiesta riattivata allo stato `Nuova`, rimuovere la
  data di chiusura, conservare la prima attivazione e registrare utente e data
  dell'operazione applicando il controllo `rowversion`;
- **270:** non esporre eliminazioni fisiche nella gestione ordinaria; una
  futura pulizia definitiva richiedera una funzione amministrativa separata e
  una decisione esplicita.

**Riscontri [C] al 26 ottobre 2026**

Nel repository sono predisposti i contratti Core, l'Application Service, il
repository ADO.NET, le pagine Razor operative, i filtri, l'annullamento, i
collegamenti, gli allegati, la dashboard, la stampa e lo script incrementale
`TEC-013_01_Gestione_Richieste_Clienti.sql`. Lo script attende la baseline
`2026102601`, aggiunge audit e `rowversion`, crea nove procedure e registra la
versione `2026102602` con impronta SHA-256.

La soluzione compila con zero errori. Il controllo ScriptDom ha validato lo
script esterno e tutte le nove definizioni dinamiche; risultano superati 32
test Data e 41 test Web. Persistono gli avvisi NuGet noti relativi a
`System.Security.Cryptography.Pkcs` 9.0.13.

Lo script `TEC-013_01` risulta installato nel database con versione
`2026102602` e impronta verificata. Sono stati collaudati a runtime apertura
dell'elenco, creazione, modifica, annullamento logico, filtri combinati e
allegati. Il collegamento completo richiesta-preventivo resta da collaudare.

Per le decisioni 266-270 sono stati installati e collaudati il comando
applicativo, la pagina Razor di conferma e lo script incrementale
`TEC-013_02_Riattivazione_Richieste_Clienti.sql`, che porta lo schema a
`2026102701`. Il collaudo runtime ha confermato anche la trasformazione della
richiesta in preventivo.

### 5.18 Decisioni TEC-014 — Gestione base Campionature

**Classificazione:** [D].

**Stato:** chiusa per l'ambito base approvato dalle decisioni 271-280.
L'installazione dello script e il collaudo runtime restano verifiche operative
da registrare separatamente se non gia eseguite.

**Data di approvazione:** 27 ottobre 2026.

**Fonte dell'approvazione:** conferma esplicita delle decisioni 271-275 nella
sessione Work.

Le decisioni approvate sono:

- **271:** sostituire la pagina dimostrativa Campionature con le pagine
  operative `Elenco`, `Nuova`, `Dettaglio` e `Modifica`, alimentate dai dati
  reali;
- **272:** rendere obbligatorio per ogni campionatura il collegamento a una
  richiesta cliente;
- **273:** mantenere facoltativi preventivo e variante, verificando che il
  preventivo appartenga alla richiesta e la variante al preventivo;
- **274:** consentire la creazione sia dall'elenco Campionature sia dal
  dettaglio Richiesta Cliente, con preselezione di richiesta, cliente, oggetto
  e priorita;
- **275:** non riutilizzare direttamente la procedura legacy
  `sp_CreaCampionaturaDaRichiesta`; distribuire procedure versionate e
  transazionali con numerazione annuale concorrente, validazione, audit e
  controllo `rowversion`.

**Riscontri [C] al 27 ottobre 2026**

Nel repository sono predisposti contratti Core, Application Service,
repository ADO.NET, pagine Razor, collegamenti da sidebar, dashboard e
richiesta cliente e lo script incrementale
`TEC-014_01_Gestione_Campionature.sql`. Lo script richiede `2026102701` e
registra `2026102702` con codice `TEC-014-BASE`. Rilievi, adeguamenti,
allegati e azioni dedicate di chiusura o annullamento restano fuori da questo
pacchetto e richiedono decisioni successive.

La soluzione compila con zero errori. Sono stati superati 37 test Data e 44
test Web. ScriptDom ha validato lo script esterno e tutti i 13 batch dinamici;
l'impronta SHA-256 dichiarata e stata ricalcolata e verificata. Persistono gli
avvisi NuGet noti relativi a `System.Security.Cryptography.Pkcs` 9.0.13. Lo
script non e stato eseguito sul database e il flusso non e ancora collaudato a
runtime.

Estensione allegati approvata il 27 ottobre 2026:

- **276:** usare la chiave tecnica allegato `Campionature`, associata a
  `IdCampionatura`;
- **277:** mostrare nel dettaglio Campionatura la gestione MB-01 completa con
  inserimento, apertura, download ed eliminazione;
- **278:** proteggere tutte le operazioni con il permesso applicativo
  `frmCampionature` e verificare l'esistenza della campionatura durante
  l'upload;
- **279:** riutilizzare lo storage configurato da `PercorsoRootAllegati`, i
  metadati in `dbo.Allegati` e l'eliminazione fisica definitiva gia approvati
  per MB-01;
- **280:** conservare gli allegati durante modifiche e cambi di stato, senza
  cancellazioni automatiche o propagazioni verso richiesta, preventivo o
  variante.

L'estensione non richiede modifiche allo schema: l'associazione generica
`Entita` e `IdEntita` di `dbo.Allegati` supporta gia la nuova chiave. Nel
repository sono predisposti la chiave applicativa, la mappatura del permesso,
il controllo di esistenza in upload e la griglia allegati nel dettaglio della
campionatura. TEC-014 risulta chiusa per l'ambito base; rilievi, adeguamenti e
ulteriori transizioni operative costituiscono evoluzioni distinte.

### 5.19 Decisioni TEC-015 — Rilievi e adeguamenti campionatura

**Classificazione:** [D].

**Stato:** decisioni 281-305 approvate e implementate nel repository. I cinque
aggiornamenti risultano installati e collaudati dall'utente per i casi
riproducibili.

**Data di approvazione:** dal 29 ottobre al 2 novembre 2026.

**Fonte dell'approvazione:** conferma esplicita delle decisioni 281-285,
286-290 e 291-295 con integrazione della decisione 292, quindi delle decisioni
296-300 e 301-305, ciascuna seguita dall'approvazione della relativa
implementazione, nella sessione Work.

Le decisioni approvate sono:

- **281:** gestire nel dettaglio della campionatura i rilievi qualitativi e gli
  eventuali adeguamenti del preventivo derivanti da essi;
- **282:** consentire piu rilievi per campionatura; ogni rilievo appartiene a
  una sola campionatura e riceve un numero progressivo univoco nel proprio
  contesto, assegnato transazionalmente dal database;
- **283:** richiedere un tipo di problematica attivo e mantenere facoltativa la
  problematica standard, filtrata per tipo e stato attivo; la selezione propone
  descrizione e soluzione standard, entrambe modificabili;
- **284:** utilizzare gli stati `Aperto`, `In Analisi`, `Soluzione Proposta`,
  `Risolto`, `Respinto` e `Chiuso`; `Risolto` indica una soluzione eseguita ma
  ancora da verificare, mentre `Respinto` e `Chiuso` sono finali e determinano
  automaticamente la data di chiusura;
- **285:** creare ogni adeguamento mediante un'azione esplicita da uno specifico
  rilievo della stessa campionatura; la creazione imposta la richiesta di
  adeguamento ma non modifica automaticamente preventivo, variante o totali.

Il secondo pacchetto approvato stabilisce inoltre:

- **286:** esporre per rilievi e adeguamenti le azioni reali `Apri`, `Modifica`
  ed `Elimina`, con conferma prima delle eliminazioni;
- **287:** consentire la modifica dei dati descrittivi e tecnici di un rilievo
  non finale, mantenendo immutabili campionatura, numero progressivo e
  identita; i rilievi `Respinto` e `Chiuso` restano in sola lettura;
- **288:** consentire l'eliminazione fisica di un rilievo soltanto nello stato
  `Aperto` e in assenza di adeguamenti collegati, mostrando un errore
  funzionale negli altri casi;
- **289:** consentire modifica ed eliminazione degli adeguamenti non applicati;
  un adeguamento applicato costituisce storico e resta in sola lettura;
- **290:** quando viene eliminato l'ultimo adeguamento di un rilievo, azzerare
  `RichiedeAdeguamentoPreventivo` e, se lo stato e `Soluzione Proposta`,
  riportarlo a `In Analisi`; eliminazione e riallineamento devono avvenire
  nella stessa transazione con controllo `rowversion`.

Il terzo pacchetto approvato stabilisce inoltre:

- **291:** applicare ai rilievi una matrice esplicita delle transizioni
  ordinarie: `Aperto` verso `In Analisi` o `Respinto`; `In Analisi` verso
  `Soluzione Proposta` o `Respinto`; `Soluzione Proposta` verso `In Analisi` o
  `Risolto`; `Risolto` verso `In Analisi` o `Chiuso`; `Respinto` e `Chiuso`
  sono finali per gli operatori;
- **292:** riservare al ruolo `ADMIN` le correzioni esterne alla matrice e la
  riapertura degli stati finali, richiedendo una motivazione obbligatoria e un
  audit con stato precedente, nuovo stato, amministratore e data. Questa
  costituisce la regola architetturale generale per ogni procedura dotata di
  stato, da applicare ai singoli moduli dopo la ricognizione del relativo
  workflow; in questo pacchetto viene implementata soltanto sui rilievi di
  campionatura;
- **293:** associare allegati MB-01 autonomi a ogni rilievo tramite la chiave
  `CampionatureRilievi` e l'identificativo del rilievo;
- **294:** associare allegati MB-01 autonomi a ogni adeguamento tramite la
  chiave `CampionatureAdeguamenti` e l'identificativo dell'adeguamento;
- **295:** impedire l'eliminazione di un rilievo o di un adeguamento che
  possiede allegati, richiedendo la loro eliminazione esplicita prima di
  eliminare l'entita principale.

Il quarto pacchetto approvato stabilisce inoltre:

- **296:** applicare un adeguamento con due azioni esplicite, `Prepara variante`
  e `Conferma applicazione`; entrambe richiedono i permessi Campionature e
  Preventivi e la sola registrazione dell'adeguamento non modifica il
  preventivo;
- **297:** mantenere invariati il preventivo e la variante di origine,
  registrando separatamente sull'adeguamento la variante generata;
- **298:** durante la preparazione clonare integralmente righe, componenti,
  materiali e lavorazioni nella nuova variante, conservando le identita e le
  gerarchie operative definite da TEC-001; gli allegati non vengono copiati
  automaticamente;
- **299:** consentire la conferma soltanto se la variante generata esiste,
  appartiene allo stesso preventivo ed e stata ricalcolata; la conferma rende
  storico l'adeguamento, registra utente e data, collega la variante generata e
  porta il rilievo a `Risolto`. Gli importi stimati restano dati di confronto e
  non sostituiscono i totali ricalcolati;
- **300:** consentire prima della conferma l'annullamento della preparazione,
  disattivando la variante generata e riportando l'adeguamento allo stato
  proposto; dopo la conferma l'applicazione e immutabile e ogni correzione
  richiede un nuovo adeguamento.

Il quinto pacchetto approvato stabilisce inoltre:

- **301:** applicare alla testata della campionatura la matrice ordinaria
  `Aperta` verso `In Lavorazione` o `Annullata`; `In Lavorazione` verso
  `In Verifica` o `Annullata`; `In Verifica` verso `In Lavorazione`,
  `Inviata al Cliente` o `Annullata`; `Inviata al Cliente` verso
  `In Verifica`, `In Lavorazione`, `Approvata` o `Respinta`; `Approvata` e
  `Respinta` verso `Chiusa`. Per gli operatori `Chiusa` e `Annullata` sono
  stati finali;
- **302:** consentire agli operatori soltanto le transizioni della matrice e
  riservare al ruolo `ADMIN` le correzioni esterne, comprese le riaperture,
  richiedendo una motivazione e registrando stato precedente, nuovo stato,
  amministratore e data;
- **303:** creare ogni campionatura nello stato `Aperta`, senza esito, data di
  consegna effettiva o data di chiusura; stato, esito e date operative non
  appartengono alla modifica generica e sono gestiti da un'azione dedicata nel
  dettaglio;
- **304:** richiedere la data di consegna effettiva per il passaggio a
  `Inviata al Cliente`; impedire approvazione, rifiuto e chiusura finche
  esistono rilievi non finali; impedire la chiusura con adeguamenti ancora
  proposti o preparati, mentre quelli applicati non costituiscono un blocco;
- **305:** vincolare l'esito allo stato: `Approvata` ammette `Positivo` o
  `Positivo con modifiche`, `Respinta` richiede `Negativo` e il ritorno a
  `In Lavorazione` puo registrare `Da rifare`; `Chiusa` e `Annullata`
  valorizzano automaticamente la data di chiusura, mentre una riapertura
  amministrativa la azzera conservando l'audit.

**Riscontri [C] al 2 novembre 2026**

Nel repository sono predisposti contratti Core, Application Service,
repository ADO.NET, modelli UI e pagine Razor per elenco e creazione dei
rilievi, consultazione e aggiornamento dello stato e registrazione degli
adeguamenti proposti. Il dettaglio Campionatura espone i dati reali di rilievi
e adeguamenti.

La soluzione, compilata in un output isolato per non interferire con
l'istanza applicativa aperta, compila con zero errori. Sono stati superati 68
test Data e 49 test Web. Persistono gli avvisi NuGet gia noti relativi a
`System.Security.Cryptography.Pkcs` 9.0.13.

Lo script incrementale
`TEC-015_01_Rilievi_Adeguamenti_Campionature.sql` richiede la versione
`2026102702`, aggiunge audit e `rowversion`, rende univoco il numero del rilievo
nella campionatura, crea otto procedure operative e registra la versione
`2026102901` con codice `TEC-015`. L'utente ha riferito di averlo applicato
senza errori e ha verificato la visualizzazione dei rilievi e degli
adeguamenti; non e stata eseguita in questa sessione una query indipendente al
registro del database. ScriptDom aveva validato il batch esterno e tutti i 23
batch dinamici; l'impronta SHA-256 dichiarata risultava coincidente.

Il secondo script
`TEC-015_02_Modifica_Eliminazione_Rilievi_Adeguamenti.sql` richiede la versione
`2026102901`, aggiunge l'audit di modifica degli adeguamenti e installa le
procedure di dettaglio, modifica ed eliminazione controllata. Registra la
versione `2026102902` con codice `TEC-015-MODIFICA`. ScriptDom ha validato il
batch esterno e tutti i 7 batch dinamici; l'impronta SHA-256 dichiarata e
coincidente. L'utente ha riferito di aver applicato lo script e ha verificato
con esito positivo: modifica del rilievo, eliminazione del rilievo aperto senza
adeguamenti, blocco dell'eliminazione in presenza di adeguamenti, modifica di
un adeguamento proposto, eliminazione dell'ultimo adeguamento con azzeramento
della richiesta e ritorno a `In Analisi`, sola lettura dei rilievi finali.
Il blocco runtime dell'adeguamento applicato e stato successivamente verificato
nel collaudo del quarto aggiornamento.

Il terzo script
`TEC-015_03_Workflow_Stati_Allegati.sql` richiede la versione `2026102902`,
installa la matrice delle transizioni, l'audit delle correzioni amministrative
e i blocchi di eliminazione in presenza di allegati. Registra la versione
`2026103001` con codice `TEC-015-WORKFLOW`. ScriptDom ha validato il batch
esterno e tutti i 6 batch dinamici; l'impronta SHA-256 dichiarata coincide con
il payload normalizzato. L'utente ha riferito di aver applicato lo script senza
errori e di aver completato con esito positivo il collaudo runtime delle
decisioni 291-295. Non e stata eseguita in questa sessione una query
indipendente al registro delle versioni del database.

Il quarto script
`TEC-015_04_Applicazione_Adeguamenti.sql` richiede la versione `2026103001`,
separa la variante di origine da quella generata, installa le procedure di
preparazione, annullamento e conferma e registra la versione `2026103002` con
codice `TEC-015-APPLICAZIONE`. ScriptDom ha validato il batch esterno e tutti i
13 batch dinamici e l'impronta SHA-256 dichiarata coincide con il payload
normalizzato. L'utente ha riferito di aver applicato lo script e ha verificato
con esito positivo: preparazione della variante, conservazione dell'origine,
clonazione di righe, componenti, materiali e lavorazioni senza allegati,
annullamento della preparazione, nuova preparazione e conferma definitiva con
passaggio del rilievo a `Risolto`, registrazione dell'applicazione e blocco
delle operazioni successive. Non e stata eseguita in questa sessione una query
indipendente al registro delle versioni del database.

Il quinto script
`TEC-015_05_Workflow_Stato_Campionature.sql` richiede la versione
`2026103002`, installa la matrice della testata, l'audit delle correzioni
amministrative e i vincoli fra stato, esito, consegna, rilievi e adeguamenti.
Registra la versione `2026110201` con codice
`TEC-015-CAMPIONATURA-WORKFLOW`. ScriptDom ha validato il batch esterno e
tutti i 6 batch dinamici; l'impronta SHA-256 dichiarata coincide con il
payload normalizzato. L'utente ha riferito di aver applicato lo script senza
errori e ha collaudato con esito positivo: transizioni ordinarie senza audit,
obbligo della consegna effettiva per l'invio, blocco in presenza di rilievi
non finali, approvazione e chiusura con esito coerente, valorizzazione della
data di chiusura, riapertura amministrativa con motivazione e audit e blocco
della chiusura con adeguamenti non applicati. Non e stata eseguita in questa
sessione una query indipendente al registro delle versioni del database.

La ricognizione dei workflow di stato degli altri moduli e le decisioni
successive alla 305 restano fuori da questo pacchetto.

### 5.19 Decisioni TEC-016 — Gestione anagrafiche

**Classificazione:** [D].
**Stato:** approvate.
**Data di approvazione:** 3 novembre 2026.
**Fonte dell'approvazione:** conferma esplicita nella sessione Work.

Il primo pacchetto approvato stabilisce:

- **306:** creare un'area autonoma `Anagrafiche`, raggiungibile dalla
  dashboard e dalla navigazione applicativa, con collegamenti soltanto alle
  gestioni realmente disponibili;
- **307:** suddividere le anagrafiche in dati di base, prodotto e costo,
  struttura produttiva, approvvigionamento e tabelle tecniche di sistema,
  rispettandone le dipendenze nell'ordine di implementazione;
- **308:** fornire per ogni gestione ricerca con filtri, dettaglio, nuovo,
  modifica ed eliminazione o disattivazione, applicando i componenti PFW,
  label esplicite, evidenza dei campi obbligatori e lookup per gli
  identificativi;
- **309:** consentire la cancellazione fisica soltanto per record mai
  utilizzati; i record referenziati devono essere conservati e disattivati,
  senza cancellazioni a cascata implicite;
- **310:** limitare il primo pacchetto applicativo a `UnitaMisura` e
  `TipiNodoDistinta`, adeguandole al modello comune con stato attivo, audit e
  controllo di concorrenza. Articoli, materiali, lavorazioni, distinte,
  modelli ciclo e fornitori saranno affrontati in pacchetti successivi.

**Riscontri [C] al 3 novembre 2026**

Nel repository sono predisposti il contratto Core condiviso, il repository
ADO.NET, le pagine Razor dell'area Anagrafiche e l'aggiornamento SQL
`TEC-016_01_Anagrafiche_Base.sql`. Lo script dichiara la versione
`2026110301`, richiede `2026110201`, aggiunge audit e `rowversion`, installa
le procedure operative e predispone il permesso `frmAnagrafiche` per il ruolo
`ADMIN`. L'utente ha riferito di aver applicato lo script al database senza
errori il 3 novembre 2026; non e stata eseguita una query indipendente al
registro `VersioniSchema`.

Il collaudo runtime e stato completato dall'utente con esito positivo per
entrambe le gestioni: caricamento e filtri, creazione, modifica con audit,
disattivazione, riattivazione ed eliminazione di record non referenziati. Sono
stati inoltre verificati il blocco dell'eliminazione di un'unita di misura
utilizzata da `Materiali` e il blocco dell'eliminazione di un tipo nodo
utilizzato da `DistintaBaseNodi`.

Il secondo pacchetto approvato stabilisce:

- **311:** limitare il secondo pacchetto TEC-016 alle anagrafiche `Materiali`
  e `Lavorazioni`; articoli, distinte base, modelli ciclo e fornitori restano
  fuori dall'ambito;
- **312:** gestire per i materiali codice, descrizione, unita di misura, tipo
  (`MateriaPrima`, `Accessorio`, `Semilavorato`), costo unitario non negativo,
  gestione ad acquisto e fornitore predefinito opzionale soltanto quando il
  materiale e gestito ad acquisto;
- **313:** gestire per le lavorazioni codice, descrizione, tipologia interna o
  esterna, costo orario e tempi standard non negativi, acquistabilita esterna
  e fornitore predefinito opzionale soltanto per lavorazioni acquistabili
  esternamente;
- **314:** consentire la cancellazione fisica di materiali e lavorazioni
  soltanto in assenza di riferimenti da distinte, preventivi, modelli ciclo,
  associazioni fornitori, ordini e altri documenti collegati; in presenza di
  riferimenti l'elemento deve essere disattivato. Modifica, stato ed
  eliminazione sono soggetti ad audit e controllo di concorrenza;
- **315:** considerare costi e tempi dell'anagrafica valori predefiniti per i
  nuovi utilizzi, senza aggiornamento retroattivo dei preventivi, delle
  distinte o degli altri documenti esistenti.

**Riscontri [C] del secondo pacchetto al 3 novembre 2026**

Nel repository sono predisposti i modelli e il contratto Core, il repository
ADO.NET, i form e le pagine Razor di ricerca, dettaglio, creazione, modifica,
stato ed eliminazione per entrambe le anagrafiche. Lo script incrementale
`TEC-016_02_Materiali_Lavorazioni.sql` dichiara la versione `2026110302`,
richiede `2026110301`, aggiunge audit e `rowversion` e installa lookup e
procedure operative. L'utente ha riferito di aver applicato lo script al
database di test senza errori il 3 novembre 2026; non e stata eseguita una
query indipendente al registro `VersioniSchema`. Il comportamento runtime e
stato collaudato dall'utente con esito positivo per entrambe le anagrafiche:
caricamento e filtri, creazione, modifica, audit, disattivazione,
riattivazione, eliminazione dei record non utilizzati e blocco dei record
referenziati.

Il terzo pacchetto approvato stabilisce:

- **316:** gestire l'anagrafica `Articoli` comprensiva dei relativi allegati;
  nodi, materiali e lavorazioni della distinta base restano fuori dal
  pacchetto e saranno affrontati successivamente;
- **317:** gestire per gli articoli codice univoco, descrizione, versione,
  cliente opzionale, stato attivo e note tecniche, aggiungendo audit e
  controllo di concorrenza tramite `rowversion`. Le modifiche anagrafiche non
  devono aggiornare retroattivamente preventivi, modelli o componenti gia
  esistenti;
- **318:** selezionare il cliente tramite lookup. In creazione o sostituzione
  il cliente deve essere attivo; un cliente disattivato successivamente deve
  restare visibile e conservabile sull'articolo esistente;
- **319:** consentire l'eliminazione fisica di un articolo soltanto in assenza
  di riferimenti da distinte, preventivi, modelli preventivo, componenti e
  allegati. Non sono ammesse cancellazioni implicite a cascata; un articolo
  referenziato deve essere disattivato;
- **320:** integrare gli allegati mediante il modulo MB-01 con chiave tecnica
  `Articoli` e permesso dell'area Anagrafiche, mantenendo upload, apertura,
  download ed eliminazione esplicita. Gli allegati devono essere rimossi
  esplicitamente prima dell'eventuale eliminazione fisica dell'articolo.

**Riscontri [C] del terzo pacchetto al 4 novembre 2026**

Nel repository sono predisposti i modelli e il contratto Core, il repository
ADO.NET, i form e le pagine Razor di ricerca, dettaglio, creazione, modifica,
stato ed eliminazione controllata dell'anagrafica articoli. La pagina di
dettaglio integra il modulo generico MB-01 con chiave tecnica `Articoli` e
permesso dell'area Anagrafiche. L'upload verifica inoltre l'esistenza
dell'articolo sul server; apertura, download ed eliminazione verificano il
permesso tramite i metadati dell'allegato.

Lo script incrementale `TEC-016_03_Articoli_Allegati.sql` dichiara la versione
`2026110401`, richiede `2026110302`, aggiunge audit e `rowversion` e installa
lookup e procedure operative. L'utente ha riferito di aver applicato lo script
al database di test il 4 novembre 2026; non e stata eseguita una verifica
indipendente del registro `VersioniSchema`.

Il collaudo runtime guidato e stato completato con esito positivo per apertura
dell'elenco, creazione, modifica e audit, disattivazione e riattivazione,
upload, apertura, download ed eliminazione degli allegati, eliminazione di un
articolo privo di riferimenti e blocco dell'eliminazione di un articolo
referenziato.

Il quarto pacchetto approvato stabilisce:

- **321:** gestire per ogni articolo una distinta base costituita da un albero
  di nodi. Nel modello corrente l'articolo svolge il ruolo di testata; il
  pacchetto non introduce una tabella testata distinta ne un versionamento
  autonomo della distinta;
- **322:** ammettere un solo nodo radice attivo per articolo e garantire che
  tutti i discendenti appartengano allo stesso articolo. Devono essere vietati
  cicli, auto-associazioni e collegamenti a discendenti; il livello deve essere
  calcolato dal sistema, mentre quantita base e ordinamento devono essere
  validati. Le modifiche non aggiornano retroattivamente i preventivi
  esistenti;
- **323:** associare materiali e lavorazioni a uno specifico nodo, scegliendoli
  dalle rispettive anagrafiche attive. Quantita, scarto, tempi e costi devono
  essere non negativi e vengono copiati nella distinta come valori
  modificabili, senza aggiornamento automatico successivo. Sullo stesso nodo
  non sono ammessi materiali duplicati; una lavorazione puo ripetersi soltanto
  con una sequenza distinta;
- **324:** applicare audit e controllo di concorrenza tramite `rowversion` a
  nodi, materiali e lavorazioni della distinta. Non sono ammesse cancellazioni
  a cascata implicite. Un nodo puo essere eliminato fisicamente soltanto se
  privo di figli, materiali, lavorazioni, allegati e riferimenti operativi; non
  possono esistere figli attivi sotto un padre disattivato;
- **325:** realizzare la gestione mediante un albero navigabile con dettaglio
  del nodo e schede Materiali, Lavorazioni e Allegati, rispettando i componenti
  PFW. Il modulo MB-01 deve essere esteso con le chiavi tecniche
  `DistintaBaseNodi`, `DistintaMateriali` e `DistintaLavorazioni`, protette dal
  permesso Anagrafiche. Gli allegati devono essere rimossi esplicitamente prima
  dell'eliminazione fisica dell'elemento associato.

Duplicazione completa della distinta, revisioni autonome, importazione massiva
e propagazione automatica sui preventivi restano fuori dal quarto pacchetto.

**Stato del quarto pacchetto al 6 novembre 2026**

Le decisioni 321–325 sono approvate. Nel repository sono predisposti il
contratto Core, il repository ADO.NET, le pagine Razor per elenco articoli,
albero distinta, nodi, materiali e lavorazioni, e l'estensione MB-01 per le
tre entita approvate. Lo script incrementale
`TEC-016_04_Distinte_Base.sql` dichiara la versione `2026110501`, richiede
`2026110401`, aggiunge audit, `rowversion`, costo unitario dei materiali e
procedure operative con controlli gerarchici.

L'utente ha riferito di aver applicato lo script al database di test senza
errori il 6 novembre 2026; non e stata eseguita una verifica indipendente del
registro `VersioniSchema`.

Il collaudo runtime guidato e stato completato con esito positivo per apertura
e navigazione della distinta, creazione e modifica della gerarchia, materiali
e lavorazioni, valori proposti, ordinamento e vincoli di duplicazione. Sono
stati inoltre verificati i vincoli su radice unica, cicli e stati padre-figlio,
le eliminazioni controllate e la gestione completa degli allegati distinti per
nodo, materiale e lavorazione.

Il 10 novembre 2026 l'utente ha completato con esito positivo il collaudo
runtime della nuova visualizzazione ad albero della distinta, del menu
organizzato secondo il flusso operativo e del report PDF scaricabile con i
dati del database di test.

Il quinto pacchetto, approvato il 12 novembre 2026, stabilisce:

- **326:** realizzare nell'area Anagrafiche la gestione completa dei modelli
  ciclo, con ricerca, dettaglio, nuovo, modifica, stato ed eliminazione
  controllata, protetta dal permesso `frmAnagrafiche`;
- **327:** gestire sulla testata codice univoco obbligatorio, descrizione
  obbligatoria, note e stato attivo, aggiungendo audit e controllo di
  concorrenza tramite `rowversion`;
- **328:** comporre il modello mediante righe ordinate che selezionano una
  lavorazione e copiano numero riga, sequenza, tempi e costi come valori non
  negativi e modificabili, senza aggiornamenti retroattivi. Anche le righe
  utilizzano audit e `rowversion`;
- **329:** consentire l'eliminazione fisica soltanto in assenza di righe,
  allegati e riferimenti da distinte, modelli preventivo e preventivi. Non sono
  ammesse cancellazioni a cascata; i riferimenti storici inattivi restano
  visibili e non sono selezionabili per nuovi inserimenti;
- **330:** integrare MB-01 sulla sola testata con chiave tecnica
  `ModelliCiclo`. Allegati sulle righe, applicazione automatica ai preventivi,
  procedura storica `sp_ApplicaModelloCicloARigaPreventivo` e importazione
  massiva restano fuori dal pacchetto.

**Stato del quinto pacchetto al 12 novembre 2026**

Le decisioni 326–330 sono approvate e la relativa implementazione e stata
autorizzata. Nel repository sono predisposti contratto Core, repository
ADO.NET, pagine Razor per testata e righe, integrazione allegati e script
incrementale `TEC-016_05_Modelli_Ciclo.sql`, versione `2026111201`. L'utente ha
riferito di aver applicato lo script al database di test senza errori il 12
novembre 2026; non e stata eseguita una verifica indipendente del registro
`VersioniSchema`. La soluzione compila con zero errori e sono stati superati
68 test Data e 67 test Web. ScriptDom ha validato lo script esterno e tutti i
23 batch dinamici; l'impronta SHA-256 dichiarata coincide con il payload
normalizzato. Il collaudo runtime ha verificato con esito positivo
disattivazione, riattivazione ed eliminazione controllata della testata. Il
collaudo delle righe ha verificato creazione, valori proposti dalla
lavorazione, modifica di tempi e costi, blocco del numero riga duplicato ed
eliminazione. Il collaudo conclusivo ha verificato upload, apertura, download ed eliminazione
degli allegati della testata e il blocco dell'eliminazione del modello in
presenza di allegati. Il quinto pacchetto TEC-016 risulta quindi collaudato per
l'ambito approvato dalle decisioni 326–330.

Il sesto pacchetto, approvato il 12 novembre 2026, stabilisce:

- **331:** introdurre una testata autonoma della distinta base, collegata
  all'articolo, e revisioni numerate. Le distinte attuali devono essere migrate
  senza perdita di dati come revisione iniziale; nodi, materiali e lavorazioni
  devono appartenere alla specifica revisione. Per ogni distinta puo esistere
  una sola revisione pubblicata utilizzabile nei nuovi preventivi;
- **332:** gestire le revisioni negli stati `Bozza`, `Pubblicata` e `Superata`.
  La bozza e modificabile, la revisione pubblicata e immutabile e la precedente
  diventa superata nella stessa transazione quando viene pubblicata la nuova.
  Il cambio di stato e riservato ad `ADMIN`, con motivazione e audit secondo la
  regola generale approvata per gli stati procedurali;
- **333:** consentire la duplicazione completa in una nuova revisione della
  stessa distinta oppure nella distinta di un altro articolo. Devono essere
  creati nuovi identificativi e rimappate le relazioni padre-figlio, copiando
  albero, materiali, lavorazioni, valori tecnici ed economici e allegati come
  file fisicamente indipendenti. Audit, `rowversion` e stato pubblicato non
  vengono copiati e la destinazione nasce sempre in `Bozza`;
- **334:** introdurre un'importazione massiva mediante modello Excel per nodi,
  materiali e lavorazioni, con chiavi esplicite per la gerarchia. Sono
  obbligatorie anteprima, validazione per riga, applicazione transazionale su
  una revisione in bozza, audit del file e protezione dalla ripetizione dello
  stesso contenuto. Gli allegati restano esclusi dall'importazione massiva;
- **335:** alla creazione o selezione di una riga preventivo di tipo articolo,
  applicare automaticamente uno snapshot della revisione pubblicata usando
  `IdRigaCompPrev` e `IdRigaCompPrevPadre` come identita e gerarchia operative.
  Materiali e lavorazioni devono appartenere esclusivamente al componente e
  conservare i riferimenti alla distinta e revisione d'origine. I preventivi
  esistenti non vengono aggiornati automaticamente: l'aggiornamento richiede
  anteprima, conferma, conservazione degli elementi manuali e assenza di
  vincoli operativi incompatibili. Le procedure storiche di esplosione e
  rigenerazione non devono essere riutilizzate senza riscrittura coerente con
  TEC-001.

Per la decisione 335 è approvata la seguente regola. Se un componente
importato non è più presente nella revisione di destinazione e contiene
figli, materiali o lavorazioni inseriti manualmente, l'aggiornamento si
blocca. L'anteprima indica il componente e gli elementi da ricollocare.
L'operatore li ricolloca prima di richiedere una nuova anteprima.

**Stato del sesto pacchetto al 13 novembre 2026**

Le decisioni 331–335 sono approvate. Sono state autorizzate e predisposte nel
repository le implementazioni del primo blocco, relativo alle decisioni
331–333, e del blocco 334: testata autonoma, revisioni, pubblicazione
amministrativa, immutabilita, duplicazione completa con copie indipendenti
degli allegati e importazione massiva da Excel.
Lo script incrementale e
`database/06_Aggiornamenti/TEC-016_06_Distinte_Revisioni.sql`, versione
`2026111202`, codice `TEC-016-DISTINTE-REVISIONI`. Dopo la correzione del
riferimento alla nuova colonna nel batch di migrazione, l'utente ha riferito
di aver applicato lo script senza errori sul database di test. Non e stata
eseguita una verifica indipendente del registro `VersioniSchema`. La soluzione
compila con zero errori; sono stati superati 69 test Data e 67 test Web.
ScriptDom ha validato il batch esterno e tutti i 27 batch dinamici;
l'impronta SHA-256 dichiarata coincide con il payload normalizzato. Il
collaudo runtime comunicato dall'utente ha verificato: migrazione della
distinta esistente in revisione iniziale pubblicata, consultazione senza
azioni di modifica, duplicazione in nuova bozza con albero, materiali,
lavorazioni e allegati, pubblicazione amministrativa, passaggio della
precedente revisione a `Superata`, immutabilita della revisione pubblicata,
PDF revisionato e indipendenza fisica degli allegati fra sorgente e copia. Il
blocco relativo alle decisioni 331–333 risulta collaudato.

Per la decisione 334 il repository contiene il modello Excel generato con i
lookup correnti, la pagina di caricamento e anteprima, la validazione per
foglio/riga/campo e l'applicazione transazionale limitata a una revisione
`Bozza` vuota. Il file viene riletto e validato alla conferma; il database
ricontrolla gerarchia, anagrafiche, duplicati e concorrenza, registra nome e
SHA-256 del file e impedisce la ripetizione dello stesso contenuto nella
revisione. Gli allegati restano esclusi. Lo script incrementale e
`database/06_Aggiornamenti/TEC-016_07_Distinte_Importazione_Massiva.sql`,
versione `2026111203`, codice `TEC-016-DISTINTE-IMPORTAZIONE`. La verifica
statica ha ottenuto compilazione con zero errori, 69 test Data e 70 test Web
superati, validazione ScriptDom del batch esterno e dei quattro batch dinamici
e corrispondenza dell'impronta SHA-256. Lo script non risulta ancora applicato
al database durante lo sviluppo. L'utente ha successivamente confermato
il collaudo dell'importazione di due nodi, un materiale e una lavorazione.

Per la decisione 335 lo script preparatorio
`TEC-016_08_Continuita_Nodi.sql` assegna una chiave di continuità ai nodi.
La copia verso una nuova revisione dello stesso articolo mantiene questa
chiave. I nodi delle revisioni già presenti ricevono chiavi indipendenti,
poiché manca una relazione di origine affidabile.

Lo script `TEC-016_09_Snapshot_Iniziale.sql` predispone la copia iniziale
della revisione pubblicata alla creazione della riga articolo o alla
selezione di un nuovo articolo su una riga priva di contenuti operativi.
Le copie conservano la provenienza e il calcolo iniziale avviene nella
transazione della riga. Restano da verificare su SQL Server il flusso di
salvataggio e i ricalcoli dopo modifiche alle quantità. L'aggiornamento
di una riga con contenuti passa dalla conferma esplicita. Il comando «Controlla revisione distinta» mostra dalla riga
articolo gli elementi manuali da ricollocare. La procedura di sola lettura
è installata dallo script `TEC-016_10_Anteprima_Snapshot.sql`, versione
`2026111303`. Lo script `TEC-016_11_Applica_Snapshot.sql`, versione
`2026111601`, verifica nuovamente la revisione, conserva gli elementi
manuali tramite la chiave di continuità e ricalcola i totali nella stessa
transazione. L'applicazione richiede un preventivo in bozza e si arresta
in presenza di ordini fornitori collegati o allegati sullo snapshot da
sostituire. Resta da collaudare il percorso in applicazione su SQL Server.

### 5.20 Distinta corrente e aggiornamento del preventivo

**Classificazione:** [D]. **Stato:** impostazione approvata, implementazione autorizzata.

Le decisioni 331–335 restano nello storico. Le decisioni seguenti superano
il flusso di creazione, duplicazione e pubblicazione delle revisioni per le
modifiche ordinarie alla distinta dello stesso articolo.

- **336 — Distinta corrente.** Ogni articolo ha una sola distinta corrente,
  modificabile direttamente. Un indicatore tecnico distingue le versioni
  dei dati ai fini del confronto con le copie salvate nel preventivo.
- **337 — Avviso e scelta.** All'apertura in modifica di un preventivo in
  `Bozza`, `Da Verificare` o `Pronto da Inviare`, l'applicazione segnala
  le righe articolo interessate da modifiche alla distinta, incluse le righe
  delle varianti. Per ciascuna l'operatore può aggiornare la distinta o
  mantenere i dati correnti del preventivo. Gli altri stati sono esclusi
  dall'aggiornamento della distinta.
- **338 — Effetti economici.** La conferma applica la distinta corrente e
  ricalcola nella stessa transazione quantità, costi, vendita e margini
  della riga e i riepiloghi della variante e della testata interessati.
  Il prezzo unitario manuale è preservato. Mantenere i dati attuali
  conserva struttura e importi.
- **339 — Elementi manuali.** Gli elementi inseriti nel preventivo vengono
  conservati. Se un componente rimosso contiene figli, materiali o
  lavorazioni aggiunti manualmente, l'avviso indica cosa ricollocare e
  l'aggiornamento della riga resta bloccato.
- **340 — Passaggio al nuovo modello.** La revisione pubblicata diventa
  la distinta corrente. Le bozze esistenti richiedono una gestione
  esplicita prima di ritirare il flusso di revisione. Le copie operative
  dei preventivi esistenti vengono preservate.

Il database di test consente di chiudere il flusso delle bozze di distinta
senza recuperarle o fonderle. L'installazione finale da zero deve comprendere
lo schema definitivo e soltanto i dati iniziali espressamente previsti negli
script approvati, come materiali e lavorazioni già inclusi. I dati di prova
non fanno parte dell'installazione.

**Avanzamento dell'implementazione.** Gli script `TEC-016_13` e
`TEC-016_14` introducono l'indicatore di modifica e la gestione diretta
della distinta corrente. La struttura storica resta nel database per
mantenere i riferimenti dei preventivi. Le bozze residue vengono archiviate
come superate. Lo script `TEC-016_15` registra la versione usata dalle
nuove copie della distinta e alimenta l'avviso nella modifica del preventivo.
Per le copie storiche di cui non è nota la versione applicata, l'avviso
richiede una verifica.

**[C] Consolidamento del 19 novembre 2026.** Gli script `TEC-016_16` e
`TEC-016_17` completano la conferma transazionale della distinta corrente
e il ripristino della duplicazione su altro articolo, con allegati
indipendenti. La versione richiesta dal codice è `2026111901`.
Compilazione locale riuscita e 139 test automatici superati. Gli script
nuovi sono stati verificati sintatticamente con ScriptDom.

L'utente ha dichiarato applicati gli script e confermato i collaudi di
mantenimento dei dati, aggiornamento con ricalcolo, blocco degli elementi
manuali da ricollocare, aggiornamento dopo riattivazione del nodo,
duplicazione e indipendenza degli allegati. Questi esiti runtime sono
riferiti dall'utente. Il codice aggiorna anche la selezione del nodo in
Nuovo componente e la combo Tipo materiale in Nuovo materiale libero.

### 5.21 Anagrafica Fornitori — decisioni 341–345

**Classificazione:** [D]. **Stato:** decisioni approvate il 19 novembre 2026,
implementazione autorizzata il 23 novembre 2026 con conferma esplicita
dell'utente.
**Fonte:** conferma esplicita dell'utente in questa sessione Work.

- **341 — Dati del fornitore.** Codice univoco e ragione sociale obbligatori.
  Partita IVA, codice fiscale, indirizzo, CAP, città, provincia, telefono,
  email e referente facoltativi, utilizzando i campi già presenti.
- **342 — Gestione e consultazione.** Elenco con ricerca per codice,
  ragione sociale e dati fiscali, filtro attivi/non attivi e stampa dei
  risultati. Pagine Nuovo, Dettaglio, Modifica ed Elimina conformi alla
  UI del progetto. Collegamento nel menu Anagrafiche e nella dashboard.
- **343 — Disattivazione e riattivazione.** Un fornitore disattivato resta
  consultabile nei documenti e nelle associazioni esistenti e viene escluso
  dalle nuove selezioni. Disattivazione e riattivazione riservate
  all'amministratore.
- **344 — Eliminazione controllata.** Eliminazione definitiva consentita
  soltanto in assenza di riferimenti. In presenza di collegamenti, mostrare
  le dipendenze che impediscono l'operazione e consentire la disattivazione.
- **345 — Allegati, audit e concorrenza.** Allegati sulla scheda fornitore
  tramite MB-01. Registrazione dell'utente e delle date delle operazioni,
  con controllo rowversion per evitare sovrascritture concorrenti.

La conferma delle decisioni precede la conferma dell'implementazione,
secondo il metodo concordato per ciascun pacchetto.

**[C] Implementazione predisposta.** Il pacchetto TEC-017 aggiunge le pagine
Fornitori, ricerca e stampa, allegati MB-01, dipendenze per l'eliminazione e
controllo amministrativo dei cambi di stato. Lo script
`TEC-017_01_Anagrafica_Fornitori.sql` richiede `2026111901` e registra
`2026112301`. Aggiunge audit e rowversion alla tabella esistente e una
traccia delle operazioni in `FornitoriAudit`. Applicazione al database e
collaudo runtime restano da eseguire.

**[C] Verifiche locali del 23 novembre 2026.** Compilazione riuscita,
142 test automatici superati, inclusi il rifiuto dei cambi di stato da
parte di un operatore e la mappatura dei permessi degli allegati Fornitori.
Verificati con ScriptDom i 13 blocchi SQL e verificata l'impronta del
payload. Queste verifiche non attestano l'esecuzione sul database.

**[C] Collaudo successivo riferito dall'utente.** L'utente ha confermato
l'esecuzione dello script e l'esito positivo di creazione, modifica,
ricerca, stampa, disattivazione e riattivazione, allegati, eliminazione
con e senza dipendenze, concorrenza e permessi operatore. Questi
riscontri runtime provengono dalle prove dell'utente.

### 5.22 Organizzazione delle anagrafiche — decisione 346

**[D] Decisione 346 approvata e implementazione autorizzata il 23 novembre
2026 con conferma esplicita dell'utente.** Il menu laterale espone un'unica
voce Anagrafiche. La pagina comune raccoglie Clienti e Fornitori nella
sezione Clienti e fornitori e le altre gestioni nella sezione Anagrafiche
tecniche. Entrambi gli elenchi commerciali espongono il ritorno ad
Anagrafiche. I permessi delle singole gestioni continuano a determinare
accesso e visibilità. L'indice comune è accessibile a chi dispone del
permesso Clienti oppure Anagrafiche.

**[C] Verifiche locali.** Compilazione riuscita e 145 test automatici
superati, compresi i profili con il solo permesso Clienti, il solo permesso
Anagrafiche e senza entrambi. La nuova navigazione resta da verificare
a runtime nell'applicazione aggiornata.

### 5.23 TEC-018 — Ordini fornitori, decisioni 347–351

**Classificazione:** [D]. **Stato:** decisioni approvate il 23 novembre
2026, implementazione autorizzata dalla successiva conferma esplicita
dell'utente nella stessa sessione.
**Fonte:** conferma esplicita dell'utente in questa sessione Work.

Il primo pacchetto riguarda la gestione delle bozze degli ordini fornitori.

- **347 — Testata ordine.** Un fornitore per ordine, scelto tra quelli
  attivi. Numero progressivo annuale assegnato dal sistema, data ordine,
  oggetto, note e consegna prevista. Creazione nello stato Bozza.
- **348 — Righe ordine.** Gestione delle tipologie già previste Materiale,
  Lavorazione e Nota. Materiali e lavorazioni selezionabili da anagrafica
  oppure descritti liberamente. Quantità positiva, unità di misura, prezzo
  unitario, consegna prevista e note. Le righe Nota hanno valore economico
  zero.
- **349 — Calcoli economici.** Totale riga uguale a quantità per prezzo
  unitario, arrotondato a due decimali. Totale ordine uguale alla somma
  delle righe. Salvataggio e ricalcolo nella stessa transazione. Gli importi
  dell'ordine sono autonomi rispetto a quelli del preventivo.
- **350 — Consultazione e documenti.** Elenco con filtri per numero/anno,
  fornitore, periodo, stato e oggetto. Dettaglio con testata e righe, stampa
  dell'ordine e allegati MB-01. Accesso dal menu e dalla dashboard secondo
  i permessi del modulo.
- **351 — Modifiche e controlli.** Testata e righe modificabili in Bozza.
  Eliminazione previa conferma e controllo delle dipendenze. Gli allegati
  richiedono rimozione esplicita. Audit delle operazioni e controllo di
  concorrenza con rowversion.

Il pacchetto successivo definirà generazione dai preventivi, invio,
ricezioni e transizioni di stato, comprese le correzioni amministrative.
La conferma delle decisioni precede la conferma separata
dell'implementazione secondo il metodo concordato.

**[C] Implementazione predisposta.** Il pacchetto introduce le pagine
OrdiniFornitori, i relativi repository e la policy del modulo
`frmOrdiniFornitori`. Il menu e la dashboard espongono la gestione secondo
i permessi. La pagina di stampa riprende testata, fornitore e righe.
Gli allegati usano MB-01 con chiave OrdiniFornitori.

Lo script `TEC-018_01_Ordini_Fornitori_Bozza.sql` richiede `2026112301`
e registra `2026112302`. Aggiunge audit, rowversion e numerazione annuale
con progressivo conservato anche dopo l'eliminazione di un ordine.
La modifica di un ordine numerato conserva l'anno assegnato.
I salvataggi controllano lo stato e le versioni di ordine e riga,
ricalcolano i totali nella stessa transazione e registrano l'operazione.
L'eliminazione dell'ordine richiede conferma comprensiva delle righe e si
arresta in presenza di dipendenze esterne o allegati.
La successiva esecuzione dello script e il collaudo sono documentati sotto.

**[C] Verifiche locali del 23 novembre 2026.** Compilazione riuscita e
158 test automatici superati, inclusi i controlli delle scritture fuori
Bozza, dei permessi del modulo e dei decimali italiani. Script SQL
verificato sintatticamente con ScriptDom.

**[C] Collaudo riferito dall'utente, completato il 24 novembre 2026.**
L'utente ha confermato l'esecuzione dello script e l'esito positivo di
creazione, numerazione annuale e conservazione del progressivo dopo
eliminazione, modifica della testata, materiali e lavorazioni da
anagrafica e liberi, note a importo zero, eliminazione di righe e ordini,
ricalcolo, stampa, allegati e blocco dell'eliminazione con allegati,
concorrenza su testata e righe, filtri, validazione di quantità e prezzi,
numero riga duplicato, decimali e arrotondamento. Questi riscontri
runtime provengono dalle prove dell'utente.

Il collaudo runtime con profilo operatore resta pendente perché la
gestione utenti non è ancora disponibile. I controlli dei permessi sono
coperti dai test automatici locali.

### 5.24 TEC-018 — Invio ordini, decisioni 352–356

**Classificazione:** [D]. **Stato:** decisioni approvate il 24 novembre
2026, implementazione autorizzata dalla successiva conferma esplicita
dell'utente nella stessa sessione.
**Fonte:** conferma esplicita dell'utente in questa sessione Work.

- **352 — Conferma dell'ordine.** Passaggio da Bozza a Inviato mediante
  azione esplicita. Registrazione di data e utente della conferma.
- **353 — Controlli prima dell'invio.** Fornitore attivo, almeno una riga
  Materiale o Lavorazione, quantità positive e totali ricalcolati. Le righe
  Nota possono accompagnare l'ordine.
- **354 — Documento inviato.** Alla conferma vengono conservati i dati
  del fornitore e i contenuti dell'ordine, così la stampa successiva
  riproduce quanto confermato.
- **355 — Registrazione dell'invio.** Il pulsante Segna come inviato
  registra l'invio effettuato dall'operatore. L'invio automatico tramite
  email sarà oggetto di una decisione dedicata.
- **356 — Correzione amministrativa.** Un amministratore può riportare
  un ordine Inviato in Bozza, con motivazione obbligatoria e audit,
  purché sia privo di ricezioni. La successiva conferma conserva anche
  lo storico del documento precedente.

Generazione dai preventivi e ricezioni seguiranno nei pacchetti successivi.
La conferma delle decisioni precede la conferma separata
dell'implementazione secondo il metodo concordato.

**[C] Implementazione predisposta.** Lo script
`TEC-018_02_Invio_Documenti_Storici.sql` richiede `2026112302` e registra
`2026112401` (`TEC-018-INVIO`). La conferma verifica la versione
dell'ordine, lo stato Bozza, il fornitore attivo e le righe. Ricalcolo,
passaggio a Inviato, copia JSON di testata/fornitore/righe e audit
avvengono nella stessa transazione. I documenti sono numerati per ordine,
immutabili e consultabili dal dettaglio.

La stampa di un ordine inviato usa l'ultima copia storica. Ogni copia
precedente è apribile esplicitamente anche dopo la riapertura. Per gli
ordini preesistenti senza copia storica, la stampa segnala l'uso dei dati
attuali. La riapertura è riservata ad ADMIN e richiede motivazione,
versione coerente, stato Inviato e assenza di quantità ricevute. L'audit
registra stato precedente, nuovo stato, motivazione, data e utente.
Lo storico dei documenti impedisce l'eliminazione dell'ordine anche
dopo la riapertura in Bozza.

L'applicazione dello script e il successivo collaudo riferito dall'utente
sono documentati sotto.

**[C] Verifiche locali del 24 novembre 2026.** Compilazione riuscita,
166 test automatici superati. I nuovi casi coprono la riapertura negata
all'operatore, motivazione mancante e ricezioni presenti, la lettura delle
copie storiche con date, decimali e rowversion, il documento richiesto
assente e la segnalazione degli ordini precedenti senza copia.
Verificati con ScriptDom i 13 blocchi SQL. Questi controlli non
attestano l'applicazione dello script o il collaudo sul database.

**[C] Collaudo riferito dall'utente il 24 novembre 2026.** L'utente ha
confermato l'esecuzione dello script e l'esito positivo di invio valido,
registrazione di data/utente, blocco delle modifiche dopo invio,
conservazione della stampa storica dopo modifica dell'anagrafica
fornitore, riapertura amministrativa e seconda conferma con entrambe
le versioni consultabili. Confermati i blocchi per ordine vuoto, sole
note, fornitore disattivato e motivazione di riapertura mancante, oltre
alle prove concorrenti di doppia conferma e doppia riapertura. Questi
riscontri runtime provengono dalle prove dell'utente.

Restano pendenti i collaudi runtime con profilo operatore e con ricezioni
presenti, fino alla disponibilità delle relative gestioni. I blocchi
corrispondenti sono coperti dai test automatici locali.

### 5.25 TEC-018 — Generazione dai preventivi, decisioni 357–361

**Classificazione:** [D]. **Stato:** decisioni approvate il 24 novembre
2026. Implementazione autorizzata separatamente dall'utente nella stessa
sessione, con «confermo implementazione».
**Fonte:** conferma esplicita dell'utente in questa sessione Work.

- **357 — Selezione degli elementi.** Dal preventivo o dalla singola
  riga, l'operatore apre un'anteprima dei materiali Da acquistare e delle
  lavorazioni Da acquistare esternamente, scegliendo quali ordinare.
- **358 — Fornitore.** Ogni elemento deve avere un fornitore attivo,
  proposto da quello suggerito e modificabile nell'anteprima. Gli elementi
  senza fornitore richiedono assegnazione prima della conferma.
- **359 — Quantità e prezzi.** L'anteprima propone quantità calcolate e
  costi del preventivo come quantità e prezzi d'acquisto, modificabili
  dall'operatore. La conferma conserva i valori del preventivo.
- **360 — Creazione e tracciabilità.** La conferma genera un nuovo ordine
  in Bozza per ciascun fornitore, con collegamenti puntuali a preventivo,
  riga, componente e materiale o lavorazione di origine.
- **361 — Controllo delle duplicazioni.** L'anteprima mostra le quantità
  già ordinate e propone il residuo. La conferma ripete i controlli sul
  server, gestisce richieste concorrenti e crea gli ordini nella stessa
  transazione.

La conferma delle decisioni precede la conferma separata
dell'implementazione secondo il metodo concordato.

**Implementazione locale [C], 24 novembre 2026**

La pagina `/OrdiniFornitori/Genera` si apre dal dettaglio preventivo o
dalla singola riga e richiede entrambi i permessi Preventivi e Ordini
fornitori. Le righe delle varianti sono identificate nell'anteprima e
nessun elemento viene selezionato automaticamente.

Si usa la quantità operativa già memorizzata, secondo le decisioni
165–166. Per i materiali il prezzo proposto è il costo unitario. Per le
lavorazioni è il costo totale calcolato, compresi setup e costo fisso,
diviso per la quantità e arrotondato a quattro decimali. Quantità e prezzi
di acquisto sono modificabili senza scritture sui dati del preventivo.

Il residuo sottrae le quantità degli ordini Bozza, Inviato, Parziale e
Ricevuto. Gli ordini Annullato sono esclusi. La modifica di una riga
generata conserva tipo, anagrafica, unità e origine e verifica gli aumenti
di quantità sul residuo corrente. L'eliminazione controllata della bozza
o delle sue righe libera il relativo impegno.

`TEC-018_03_Generazione_Da_Preventivi.sql` richiede `2026112401` e
registra `2026112402`, codice `TEC-018-GENERAZIONE`. Aggiunge i riferimenti
puntuali alle righe d'ordine, tre FK verso le origini e il registro delle
richieste di generazione. Le origini restano protette dall'eliminazione
finché sono referenziate. I vecchi ordini senza riferimenti univoci non
vengono attribuiti automaticamente e bloccano nuove generazioni sugli
elementi potenzialmente già ordinati, con avviso di riconciliazione.

La conferma ripete i controlli sotto transazione, blocca le origini e
serializza le scritture applicative degli ordini tramite applock. Registra
audit di testata e righe e riconosce il reinvio della stessa richiesta.
Il pacchetto è preparato localmente. Applicazione sul database e collaudo
runtime restano da eseguire.

Verifiche locali [C] eseguite per il pacchetto 357–361

- compilazione dell'intera soluzione con MSBuild, senza errori o warning
  nella verifica finale;
- 179 test automatici superati, di cui 13 nuovi casi per l'anteprima,
  la validazione, l'appartenenza alla riga e il requisito del permesso;
- controllo sintattico ScriptDom del batch e degli otto blocchi SQL
  dinamici, con verifica SHA-256 del payload;
- nessuna esecuzione SQL sul server e nessuna verifica runtime delle
  transazioni o dei nuovi vincoli dichiarata completata.

### 5.26 Integrazione alla decisione 170 — Applicazione esplicita del markup

**Classificazione:** [D]. **Stato:** approvazione funzionale e autorizzazione
all'implementazione ricevute il 25 novembre 2026 con «confermo», a seguito
della proposta di un'azione esplicita con conferma e ricalcolo.

Il markup di testata resta il valore predefinito per le nuove righe. È
approvata l'azione «Applica markup alle righe esistenti» che, dopo conferma,
aggiorna il predefinito e il markup delle righe con prezzo automatico,
ricalcolando righe, varianti e totale del preventivo. I prezzi manuali
devono essere conservati.

**Implementazione locale [C]**

La pagina `/Preventivi/ApplicaMarkup/{id}` è raggiungibile dal dettaglio e
dalla modifica del preventivo, con permesso Preventivi ereditato dalla
cartella. Mostra le righe comuni e delle varianti, la percentuale attuale e
le righe manuali. Richiede una percentuale non negativa con massimo due
decimali e una conferma esplicita. L'operazione è disponibile negli stessi
stati aperti già utilizzati per l'aggiornamento della distinta, Bozza,
Da Verificare e Pronto da Inviare. Le altre gestioni degli stati non sono
modificate da questo intervento.

Le righe manuali conservano sia markup sia prezzo unitario. Il ricalcolo
riutilizza `sp_RicalcolaTotaliRigaPreventivo`,
`sp_RicalcolaTotaliVariante` e `sp_RicalcolaTotaliPreventivo`. La testata
continua a includere soltanto le righe comuni e la variante attiva
selezionata, secondo la decisione 171. I prezzi degli ordini fornitori non
sono interessati dall'azione.

`TEC-009_09_Markup_Righe_Esistenti.sql` richiede `2026112402` e registra
`2026112501`, codice `TEC-009-MARKUP`. Crea tre procedure per impronta,
anteprima e applicazione. Non modifica le tabelle e non aggiorna dati
operativi durante l'installazione. La conferma verifica nuovamente stato
e impronta di testata, righe, materiali, lavorazioni e varianti sotto
transazione. Un errore di ricalcolo annulla l'intera applicazione.

La modifica è preparata localmente. L'applicazione dello script sul
database e il collaudo runtime del markup restano da eseguire.

Verifiche locali [C] del 25 novembre 2026

- compilazione della soluzione senza errori o warning;
- 198 test automatici superati, inclusi 19 nuovi casi per anteprima,
  conferma obbligatoria, percentuali e culture numeriche, stato, rifiuto
  dell'anteprima superata e assenza del preventivo;
- quattro blocchi SQL validati con ScriptDom e impronta SHA-256 del
  payload verificata. Queste verifiche non attestano l'esecuzione del
  ricalcolo sul server SQL.

### 5.27 Completamento della modifica delle varianti

**Classificazione:** [C]. **Fonte:** segnalazione dell'utente durante il
terzo collaudo del markup, 25 novembre 2026. Il dettaglio variante
esponeva soltanto lettura e selezione. Mancavano pagina di modifica,
elenco delle righe e collegamento per inserire una riga nella variante.
L'intervento completa le azioni UI già previste da DA-022.

Sono aggiunti Modifica, Nuova variante ed Elimina nel dettaglio e Modifica
nell'elenco varianti del preventivo. La pagina Modifica consente codice,
descrizione e note, conservando scelta, stato e valori economici. Codice
e descrizione rispettano i limiti dello schema, 30 e 250 caratteri. I
totali continuano a essere calcolati dalle righe.

Il dettaglio elenca soltanto le righe della variante nel preventivo
richiesto, con accessi alle gestioni già esistenti. Nuova riga conserva
l'associazione alla variante ed esegue i controlli di appartenenza e
stato. Le nuove operazioni di modifica dati e inserimento riga sono
consentite per una variante attiva in un preventivo Bozza, Da Verificare
o Pronto da Inviare. La modifica ripete in transazione il controllo
dell'impronta della variante per impedire sovrascritture concorrenti.

`TEC-009_10_Modifica_Varianti.sql` richiede `2026112501` e registra
`2026112502`, codice `TEC-009-VARIANTI-MODIFICA`. Aggiorna la lettura della
variante con note, stato e impronta e aggiunge le procedure di modifica,
lettura delle righe e creazione contestuale. La creazione riutilizza la
procedura operativa corrente e il relativo ricalcolo. Non modifica tabelle
o dati durante l'installazione. Script applicato e collaudo runtime non
sono ancora attestati. Il terzo collaudo del markup resta pendente.

Verifiche locali [C] del completamento varianti

- compilazione della soluzione senza errori o warning;
- 211 test automatici superati, inclusi 13 nuovi casi per modifica,
  appartenenza, stato, impronta e associazione delle righe;
- controllo sintattico ScriptDom del batch e dei quattro moduli SQL
  dinamici e verifica SHA-256 del payload. Il risultato non attesta
  l'esecuzione delle procedure sul database.

### 5.28 Scelta della variante dalla pagina Modifica

**Classificazione:** [D]. **Fonte:** conferma «ok» del 25 novembre 2026
alla proposta di aggiungere Variante scelta in modifica con selezione
atomica e ricalcolo. Integra la decisione 174.

La modifica mostra la scelta corrente e consente di cambiarla insieme a
codice, descrizione e note. Selezionare la variante sostituisce la scelta
precedente. Deselezionare la variante attualmente scelta lascia il
preventivo senza variante selezionata e il totale comprende le sole righe
comuni. Una variante non scelta lasciata deselezionata non modifica la
scelta di un'altra variante.

**Implementazione locale [C]**

Un solo salvataggio transazionale aggiorna i dati e la scelta. Il ramo di
selezione riutilizza `Preventivi_Varianti_Seleziona`, liberando prima
l'eventuale scelta precedente per rispettare l'indice univoco filtrato.
La deselezione riguarda soltanto la variante modificata. Entrambi i rami
ricalcolano variante e preventivo con le procedure correnti. Restano i
controlli di stato, appartenenza, codice univoco e impronta concorrente.

`TEC-009_11_Scelta_In_Modifica_Variante.sql` richiede `2026112502` e
registra `2026112503`, codice `TEC-009-VARIANTI-SCELTA`. Aggiorna soltanto
la procedura di salvataggio, senza modificare tabelle o dati operativi
durante l'installazione. Applicazione SQL e collaudo runtime restano da
eseguire. I test automatici della UI non attestano il ricalcolo sul server.

Verifiche locali [C] completate con compilazione senza errori o warning,
214 test automatici superati, controllo sintattico ScriptDom del batch e
del modulo SQL dinamico e verifica dell'impronta SHA-256 del payload.

### 5.29 Consolidamento dei collaudi riferiti dall'utente

**Classificazione:** [C]. **Data:** 25 novembre 2026.

L'utente ha riferito l'esecuzione senza errori degli script
`TEC-018_03_Generazione_Da_Preventivi.sql`,
`TEC-009_09_Markup_Righe_Esistenti.sql`,
`TEC-009_10_Modifica_Varianti.sql` e
`TEC-009_11_Scelta_In_Modifica_Variante.sql`, fino alla versione
`2026112503`. Il registro SQL installato non è stato ricontrollato
indipendentemente dall'agente.

Sono stati confermati dall'utente gli esiti positivi dei collaudi di
anteprima acquisti, generazione per fornitore, quantità residue, modifiche
e cancellazione delle righe ordine, concorrenza di conferma, reinvio della
richiesta, origine aggiornata, fornitore obbligatorio o disattivato,
filtro per singola riga, selezione vuota e tracciabilità delle origini.

Sono stati inoltre confermati i collaudi di applicazione del markup,
conservazione dei prezzi manuali, aggiornamento di tutte le varianti,
totale della sola variante scelta, annullamento, conferma obbligatoria,
anteprima superata, percentuali non valide, markup zero, stati chiusi e
preventivo senza righe. Per le varianti sono stati confermati ritorno al
preventivo, selezione, deselezione e conservazione dell'altra scelta.

Restano pendenti i controlli runtime della generazione con un profilo
privo di uno dei permessi richiesti e con ordini storici privi di origine
univoca. I collaudi riferiti dall'utente e i 214 test automatici locali
sono evidenze distinte. La verifica automatica non sostituisce le prove
runtime ancora pendenti.

### 5.30 TEC-019 — Gestione utenti, decisioni 367–371

**Classificazione:** [D]. **Stato:** decisioni confermate e implementazione
autorizzata separatamente il 25 novembre 2026, con «CONFERMO IMPLEMENTAZIONE».
Le proposte 362–366 sulle ricezioni ordini restano non approvate e sospese.

- **367 — Accesso amministrativo.** Amministrazione → Utenti accessibile
  soltanto ad ADMIN, con controllo server anche sulle richieste dirette.
- **368 — Gestione utenti.** Elenco ricercabile e filtrabile per stato,
  creazione, dettaglio e modifica di nome completo, stato e ruoli già
  presenti. Username obbligatorio, univoco e immutabile dopo la creazione.
- **369 — Password.** Password iniziale e reimpostazione a cura di ADMIN,
  con hashing già utilizzato dall'applicazione. Le password esistenti non
  sono consultabili e non devono comparire nei log.
- **370 — Conservazione e protezioni.** Disattivazione e riattivazione,
  senza eliminazione fisica, conservando lo storico. Vietare la
  disattivazione del proprio account e la rimozione dell'ultimo ADMIN
  attivo. Stato, ruoli e password aggiornati devono essere recepiti dalle
  sessioni già aperte alla richiesta successiva.
- **371 — Integrità e audit.** Salvataggi transazionali, concorrenza e
  audit delle operazioni amministrative. Assegnazione dei ruoli esistenti;
  la modifica dei permessi dei ruoli è rinviata a un pacchetto separato.

**Implementazione predisposta [C]**

Le pagine `/Amministrazione/Utenti` usano PFW, la policy Admin sulla
cartella e la verifica esplicita dell'attore nei PageModel. Sono previsti
elenco, creazione/modifica, dettaglio, conferma di stato e reset password.
Menu e dashboard espongono il collegamento esclusivamente ad ADMIN.
Lo storico mostra le ultime 50 operazioni. I dettagli prima/dopo sono
conservati nell'audit SQL senza password, hash o versione di sessione.

Il servizio applicativo valida dati, almeno un ruolo, versione e password
di 12–256 caratteri, riutilizzando la soglia minima di 12 già presente
nell'inizializzazione ADMIN. Hashing tramite `IPasswordHasher<UtenteAccesso>`.
I campi password sono svuotati quando il form viene ripresentato dopo
un errore. Un ruolo non attivo può essere conservato solo se già assegnato
e non conferisce accesso. Nessun ruolo o utente predefinito viene creato.

`TEC-019_01_Gestione_Utenti.sql` richiede `2026112503` e registra
`2026112504`, codice `TEC-019-UTENTI`. Estende UtentiApplicazione con
rowversion, versione di sessione, data e autore della modifica. Aggiunge
UtentiGestioneAudit append-only e le procedure per controllare ADMIN,
leggere utenti/ruoli/audit, salvare e reimpostare password. Aggiorna la
lettura di accesso senza cambiare le password esistenti. Ogni scrittura
verifica anche sul database l'amministratore attivo e la sua sessione,
serializza le modifiche agli utenti e ripete i controlli di concorrenza,
ruoli, account corrente e ultimo amministratore utilizzabile.

La verifica del cookie rilegge l'utente a ogni richiesta autenticata,
rifiuta identità disattivate, sessioni obsolete e utenti privi di password
e aggiorna i claim da ruoli e permessi effettivi prima dell'autorizzazione.
Le modifiche a stato/ruoli e il reset password ruotano la versione della
sessione. Dopo l'aggiornamento i cookie precedenti richiedono un nuovo login,
con le credenziali già impostate. Le indisponibilità della verifica negano
l'accesso. L'applicazione non esegue automaticamente la migrazione SQL.

Alla preparazione iniziale l'applicazione dello script e i collaudi runtime
restavano da eseguire; gli esiti successivi sono riportati sotto.
Questa implementazione non amplia il modulo Ordini fornitori.

**Verifiche locali [C], 25 novembre 2026.** Compilazione dell'intera
soluzione senza errori o warning e 244 test automatici superati, di cui
30 nuovi casi per accesso diretto, attore, sessioni revocate o obsolete,
aggiornamento dei claim, indisponibilità del servizio, hashing, password
non valide, conferme e versioni. Controllo sintattico ScriptDom di 11
blocchi SQL e impronta SHA-256 verificata. I test locali non attestano
l'installazione SQL, il funzionamento dei vincoli sul server o il collaudo
runtime della protezione dell'ultimo amministratore.

**Collaudo riferito dall'utente [C], 25 novembre 2026.** L'utente ha
confermato l'esecuzione dello script TEC-019 e 17 collaudi con esito
positivo, comprendenti accesso ADMIN, collegamenti menu/dashboard,
creazione con ruolo non amministrativo, consultazione senza password o
hash e registrazione dell'audit. Confermati il menu nascosto all'operatore
e l'accesso negato tramite URL diretto alla gestione utenti.

Confermati disattivazione con revoca della sessione, riattivazione, reset
password di altro utente e del proprio ADMIN, rifiuto della vecchia
password, blocco dell'auto-disattivazione e della rimozione dell'ultimo
ADMIN attivo. Verificati modifica concorrente in due schede, username
univoco e immutabile, password corte o non coincidenti, campi password
svuotati dopo errore, aggiunta e rimozione del ruolo ADMIN con nuovo login
e conseguente variazione dell'accesso, ruolo obbligatorio, conferma di
stato, annullamento, ricerca e filtri.

Questi riscontri runtime provengono dalle prove dell'utente. L'agente non
ha ricontrollato il registro SQL installato. La prova simultanea con due
amministratori che tentano di rimuovere l'ultimo accesso amministrativo
non è attestata dai collaudi riferiti; resta distinta dal blocco verificato
con un solo ADMIN e dai controlli automatici locali. La gestione dei
permessi dei ruoli rimane fuori da questo pacchetto.

### 5.31 Controllo campi — Lookup materiali e lavorazioni, decisioni 372–376

**Classificazione:** [D]. **Stato:** decisioni e implementazione confermate
separatamente dall'utente nella sessione Work del 25 novembre 2026.
Gli identificativi 372–376 sono assegnati in continuita con TEC-019.

- **372 — Compilazione iniziale.** La scelta da anagrafica o distinta propone
  i dati della sorgente soltanto nell'inizializzazione del nuovo elemento.
- **373 — Conservazione dei valori operativi.** Il salvataggio conserva
  quantita, sequenza, tempi, costi, opzioni di acquisto e fornitore modificabili
  digitati dall'operatore; non ripristina i valori economici della sorgente.
- **374 — Verifica della sorgente.** Il server verifica gli identificativi,
  l'appartenenza della voce distinta al nodo del componente e l'utilizzabilita
  dell'anagrafica. Identita, descrizione e altri dati non modificabili della
  sorgente non sono desunti dai soli campi inviati dal browser.
- **375 — Selezioni storiche.** Un fornitore gia associato e poi disattivato
  resta visibile e conservabile nella modifica del materiale o lavorazione,
  contrassegnato come valore precedente. Le nuove selezioni ammettono fornitori
  attivi; l'identificativo storico ammesso proviene dal record letto sul server.
  Materiali e lavorazioni non attivi non sono proposti per nuovi inserimenti.
- **376 — Errori di validazione.** Ripresentare il form conservando i valori
  modificabili digitati, il testo non numerico ricevuto dal binding e la
  selezione valida anche quando non compare nei risultati del filtro corrente.

**Implementazione [C].** Il caricamento dei lookup e separato dall'applicazione
dei valori iniziali nei PageModel Materiali e Lavorazioni. Il POST ricostruisce
il contesto e i dati non modificabili, mantenendo i valori operativi ricevuti.
La modifica utilizza il lookup Anagrafiche_Fornitori_Lookup gia esistente,
passando il fornitore del record corrente, con controllo anche sul server.
Le pagine conservano PFW e mostrano il riepilogo degli errori di tutti i campi;
le label dei form di inserimento interessati sono esplicite e leggibili.
Non sono necessarie modifiche a tabelle, stored procedure o VersioniSchema.

**Verifiche locali [C], 25 novembre 2026.** `dotnet test
src/Preventivi.Web.slnx -m:1 --no-restore` ha compilato la soluzione senza
segnalazioni e superato 265 test (69 Data e 196 Web), inclusi 21 nuovi casi
sui PageModel: proposta iniziale, conservazione dei valori digitati e dello
zero, errore di binding, mantenimento della selezione filtrata, sorgente di
altro nodo o disattivata, identificativi nascosti, fornitore non disponibile,
conservazione/sostituzione del fornitore storico e contesto errato.
`git diff --check` non ha rilevato errori. I repository sono simulati nei nuovi
test: non attestano il database installato o il rendering nel browser.

**Collaudo runtime ancora da eseguire.** Inserire materiale e lavorazione da
anagrafica e da distinta, modificare i valori proposti e verificare salvataggio
e riapertura. Provare un errore numerico e verificare la conservazione del form.
Su un elemento con fornitore successivamente disattivato, verificare apertura,
conservazione e sostituzione con un fornitore attivo. Queste prove non sono
attestate dai soli test automatici dei PageModel.

### 5.32 Controllo campi — Lunghezze testi, decisioni 377–381

**Classificazione:** [D]. **Stato:** decisioni e implementazione confermate
separatamente dall'utente nella sessione Work del 25 novembre 2026.

- **377 — Limiti coerenti.** Maschere, modelli e parametri di scrittura devono
  rispettare i limiti delle colonne SQL in inserimento e modifica.
- **378 — Clienti.** Codice cliente 30, ragione sociale 150, partita IVA e
  codice fiscale 20, indirizzo ed email 150 caratteri. Restano CAP 10, citta
  100, provincia 10 e telefono 50, coerenti con la tabella esistente.
- **379 — Preventivi e dettagli.** Oggetto e descrizione riga 250, descrizione
  componente e materiale 200, lavorazione 150, codice variante 30 e descrizione
  variante 250. Tipo materiale 30 e unita di misura del materiale 10.
  Le note nelle colonne NVARCHAR(MAX) non ricevono nuovi limiti funzionali.
- **380 — Validazione leggibile.** Mostrare i limiti e verificare sul server
  anche richieste che aggirano il limite HTML. In caso di errore conservare
  il testo ricevuto e ripresentare il form, con messaggi comprensibili.
- **381 — Nessun troncamento silenzioso.** Allineare i parametri di repository
  e stored procedure; rifiutare testi di scrittura troppo lunghi prima che
  ADO.NET possa troncarli. L'ampliamento delle colonne richiede una decisione
  specifica e non e incluso in questo pacchetto.

**Implementazione [C].** StringLength con messaggi italiani nei modelli Clienti
e Preventivi interessati, maxlength e indicazioni nelle maschere, controllo
esplicito dopo la ricostruzione dei dati da lookup. Il form Cliente condiviso
usa il prefisso Cliente anche per errori e valori ripresentati. I repository
controllano le lunghezze dei testi di scrittura prima di aprire la connessione.
Le ricerche non sono ampliate da questo intervento.

La migrazione `PFW_01_Lunghezze_Testi.sql` richiede `2026112504` e registra
`2026112505`, codice `PFW-LUNGHEZZE-TESTI`, richiesta dal codice aggiornato.
Verifica le colonne esistenti e allinea 20 parametri in 7 procedure,
conservandone i corpi installati. Non modifica tabelle o dati applicativi.
Le definizioni autonome Clienti_Crea e Clienti_Aggiorna sono allineate; gli
script storici versionati restano invariati. Lo script non e stato applicato
al database dall'agente; il collaudo runtime e ancora da eseguire.

**Verifiche locali [C].** Compilazione e 322 test superati (69 Data e 253 Web),
inclusi 56 nuovi casi su limiti, errori, conservazione dei valori e rifiuto
prima della connessione SQL; aggiornato anche il test della versione schema.
ScriptDom: script incrementale, due definizioni Clienti e sette procedure
risultanti dalla simulazione offline validi. Verificati SHA-256 del payload,
20 corrispondenze con le colonne della baseline e conservazione dei sette
corpi delle procedure. Questi controlli non attestano lo schema installato
o l'esecuzione della migrazione.

**Collaudo riferito dall'utente [C].** L'utente ha confermato l'esecuzione
dello script e il salvataggio/riapertura dei testi al limite per codice cliente,
riga, componente, materiale, lavorazione e variante, anche in modifica.
Il registro SQL non e stato verificato indipendentemente dall'agente.

**Correzione grafica successiva [C].** Su segnalazione dell'utente, il riepilogo
Clienti privo di errori e nascosto tramite la classe di validazione standard;
il pulsante dell'intestazione viene mostrato soltanto con testo e destinazione
effettivi. Il collegamento Nuovo Cliente nell'elenco resta disponibile.
La verifica visiva della correzione nel browser e ancora da eseguire.

### 5.33 Importazione Excel Articoli — Decisioni 382–386

**Classificazione:** [D]. **Stato:** decisioni e implementazione confermate
separatamente dall'utente nella sessione Work del 25 novembre 2026.

- **382 — Modello Excel.** Foglio Articoli con Codice articolo e Descrizione
  obbligatori, rispettivamente 50 e 200 caratteri; Versione articolo facoltativa
  di 20 caratteri, Codice cliente facoltativo di 30 e Note tecniche facoltative.
  Codici e versioni devono conservare la natura testuale e gli zeri iniziali.
- **383 — Associazione cliente.** Il file utilizza il codice e non l'ID del
  cliente. Un codice compilato deve individuare un cliente esistente e attivo.
  Il valore vuoto lascia l'articolo senza cliente. Non creare clienti impliciti.
- **384 — Solo nuovi articoli.** Creare articoli attivi come nell'inserimento
  manuale. Codici duplicati nel file o gia presenti, anche se disattivati,
  bloccano l'importazione. Nessun aggiornamento o riattivazione automatici.
- **385 — Anteprima.** Modello scaricabile e caricamento .xlsx fino a 2 MB,
  con riepilogo ed errori per foglio, riga e campo. Nessuna scrittura prima
  della conferma; un file con errori non puo essere confermato.
- **386 — Conferma atomica.** Ripetere i controlli sul server e inserire tutti
  gli articoli in una transazione. Un errore impedisce l'inserimento dell'intero
  file. Registrare autore, data, file ed esito dell'operazione.

**Implementazione [C].** L'elenco Articoli espone Importa Excel. Il modello
comprende istruzioni, foglio Articoli e clienti attivi disponibili. Colonne e
label sono leggibili e le pagine utilizzano PFW. Il lettore tratta testo inline
e stringhe condivise, controlla intestazioni e formule, ignora righe vuote e
riporta i numeri di riga originali. Le colonne facoltative possono essere
omesse; le colonne non previste sono segnalate. Gli allegati e la creazione
delle distinte non fanno parte dell'importazione Articoli.

La nuova catena e UI → IArticoliImportazioneService → repository → stored
procedure. L'anteprima interroga il database in sola lettura per duplicati e
clienti attivi, usando le stesse collation dei codici installati. La conferma
verifica un token protetto con Data Protection, valido 20 minuti e legato a
utente, nome file e SHA-256; rilegge lo stesso file e non riceve ID cliente
dal browser. Le nuove pagine richiedono il permesso Anagrafiche e conservano
antiforgery. Non viene introdotto un nuovo ruolo.

`PFW_02_Importazione_Articoli.sql` richiede `2026112505` e registra
`2026112506`, codice `PFW-IMPORT-ARTICOLI`, richiesto dall'applicazione.
Crea ArticoliImportazioni, indice univoco sulle impronte completate e trigger
che impedisce modifica/cancellazione del registro. Aggiunge
Anagrafiche_Articoli_Importazione_Valida e _Applica. La prima non modifica dati;
la seconda serializza le importazioni con sp_getapplock e ripete i controlli
con blocchi mantenuti fino al termine della transazione. Non usa MERGE e non
modifica gli articoli esistenti. I rifiuti controllati dalla procedura sono
registrati dopo il rollback, con zero articoli inseriti; gli errori di formato
o anteprima restano nella UI e non generano scritture sul database.

**Verifiche locali [C].** Compilazione tramite output temporaneo separato,
senza chiudere la sessione Visual Studio dell'utente. Superati 281 test Web e
80 test Data, per un totale di 361. I nuovi casi comprendono modello e codici
testuali, celle condivise, file vuoti/corrotti/troppo grandi, intestazioni,
formule, limiti dei campi, anteprima senza scritture, permesso Anagrafiche,
file/token modificati, cambio utente, scadenza e rifiuto concorrente simulato.
ScriptDom valida lo script esterno, due procedure e il trigger (4 batch).
Verificata l'impronta SHA-256 del payload. I test usano repository/servizi
simulati: non attestano la transazione sul server, i blocchi reali, il registro
installato o il collaudo nel browser. Nessuna migrazione e stata applicata
dall'agente; commit e push non eseguiti.

**Collaudo runtime da eseguire.** Dopo lo script e il riavvio del codice:
scaricare il modello da Articoli → Importa Excel; provare un nuovo articolo
con cliente attivo e uno senza cliente, verificare anteprima senza inserimenti,
conferma e riapertura con valori completi. Provare codice gia presente anche
disattivato, duplicato nel file, cliente inesistente/non attivo e testo oltre
limite: nessun articolo deve essere inserito. Verificare che un articolo o un
cliente cambiato dopo l'anteprima faccia rifiutare l'intero file. Verificare il
registro ArticoliImportazioni e un tentativo di conferma ripetuto. La revisione
dell'importazione Distinte base resta un pacchetto successivo.

**Applicazione riferita dall'utente [C].** L'utente ha confermato l'esecuzione
di `PFW_02_Importazione_Articoli.sql` prima di richiedere commit e push.
Il registro VersioniSchema non e stato ricontrollato dall'agente. Il collaudo
runtime dell'importazione Articoli resta da eseguire; la conferma dello script
non viene considerata conferma del collaudo.

**Collaudo Articoli riferito dall'utente [C], 26 novembre 2026.** Confermati
download/apertura del modello, anteprima di due articoli con e senza cliente,
conferma e riapertura, codici gia presenti e duplicati nel file, cliente
inesistente o non attivo, articolo disattivato gia presente, descrizione oltre
limite, inserimento concorrente del codice dopo l'anteprima e registro degli
esiti con completamento e rifiuto. Il collaudo dell'ambito Articoli e quindi
positivo secondo le prove dell'utente; non deriva da una verifica SQL autonoma
dell'agente. Questo esito aggiorna lo stato di collaudo pendente riportato sopra.

### 5.34 Importazione Excel Distinta corrente — Decisioni 387–391

**Classificazione:** [D]. **Stato:** decisioni e implementazione confermate
separatamente dall'utente nella sessione Work del 26 novembre 2026.

- **387 — Distinta corrente.** Importare sulla distinta corrente dell'articolo;
  rimuovere da pagina, modello Excel e messaggi dell'importazione i riferimenti
  obsoleti alla revisione in bozza. Gli identificativi tecnici esistenti e la
  route vengono conservati per compatibilita, senza reintrodurre un workflow
  di revisioni nell'interfaccia.
- **388 — Destinazione vuota.** Consentire l'importazione soltanto senza nodi
  preesistenti; nessuna sostituzione o fusione automatica della struttura.
- **389 — Collegamenti per codice.** Materiali e lavorazioni devono esistere
  ed essere attivi; chiavi nodo univoche nel file e riferimenti padre coerenti,
  senza richiedere ID del database all'operatore.
- **390 — Anteprima completa.** Mostrare albero, materiali, lavorazioni e valori
  da importare, con errori per foglio/riga/campo. Nessuna scrittura di anteprima.
- **391 — Conferma controllata.** Ripetere i controlli nella transazione,
  rilevare cambiamenti dopo l'anteprima, impedire doppie importazioni e
  conservare il registro degli esiti. Nessun aggiornamento dei preventivi.

**Implementazione [C].** La pagina usa le diciture Distinta corrente e un nome
modello senza suffisso di revisione. Visualizza l'albero PFW con livelli
calcolati, tutti i nodi senza il precedente taglio a 100 righe, codici, chiavi,
padri e note; materiali/lavorazioni comprendono tutte le righe, valori e note.
La validazione rifiuta formule, intestazioni duplicate e numeri non
rappresentabili nei tipi DECIMAL di destinazione senza arrotondarli.

L'anteprima e protetta con Data Protection per 20 minuti e lega file, SHA-256,
nome, utente, articolo, distinta, versione riga e identificativo operazione.
La conferma ricontrolla il contesto, la versione e le anagrafiche attive e non
riabilita il pulsante dopo un errore. Le pagine richiedono il permesso
Anagrafiche, verificano l'articolo attivo e conservano antiforgery. I dati
tecnici della conferma non sono ricavati da campi nascosti modificabili.

`PFW_03_Importazione_Distinta_Corrente.sql` richiede `2026112506` e registra
`2026112601`, codice `PFW-IMPORT-DISTINTE-CORRENTI`, ora richiesto dal codice.
Aggiorna Anagrafiche_Distinte_Importazioni_Applica con blocco per distinta,
controlli ripetuti, anagrafiche bloccate fino al commit, verifica dei conteggi,
rollback esplicito e registrazione degli esiti. Mantiene invariati il registro
storico DistinteBaseImportazioni e i suoi vincoli contro doppie importazioni.
Aggiunge DistinteBaseImportazioniEsiti per i nuovi completamenti e rifiuti,
con zero elementi importati in caso di rifiuto, e trigger di immutabilita.
Il registro aggiuntivo non ha FK al padre, per conservare l'esito anche se
una destinazione di test vuota viene successivamente rimossa. Gli errori
rilevati prima della chiamata SQL non generano scritture nel registro.
Nessuna distinta esistente viene modificata dalla migrazione; gli allegati
restano esclusi e non viene eseguito alcun ricalcolo dei preventivi.

**Verifiche locali [C].** Superati 314 test Web e 89 Data, totale 403, inclusi
albero oltre 100 nodi, ordine padre-figlio, note, precisioni, file non validi,
autorizzazione, conferma senza anteprima, file/token modificati, cambio utente,
destinazione e scadenza, versione cambiata, nuovi nodi concorrenti e anagrafica
non piu disponibile. I repository sono simulati; queste prove non attestano
la transazione sul database installato. ScriptDom valida script esterno,
procedura e trigger (3 batch). SHA-256 del payload verificato. Compilazioni
eseguite in output temporanei senza chiudere l'app o Visual Studio.
Migrazione non applicata dall'agente; collaudo runtime da eseguire dopo lo
script e il riavvio. Nessun commit o push eseguiti per questo pacchetto.

**Collaudo runtime da eseguire.** Usare un articolo attivo con distinta vuota,
scaricare il modello e verificare le diciture correnti; importare una struttura
padre-figlio con materiale e lavorazione, verificare l'anteprima completa e
confermare. Riaprire la distinta e confrontare gerarchia, valori e note.
Provare duplicati/cicli/riferimenti errati, anagrafiche non attive, precisione
numerica oltre limite, distinta non vuota, cambiamento dopo l'anteprima e
conferma ripetuta. Controllare il registro storico e quello dei nuovi esiti;
confermare che i preventivi gia presenti non siano stati aggiornati.

### 5.35 Importazione distinta semplificata — Decisioni 392–396

**Classificazione:** [D]. Decisioni e implementazione confermate separatamente
dall'utente nella sessione Work del 26 novembre 2026.

- **392 — Foglio unico.** Un solo foglio operativo Distinta, con istruzioni ed
  elenchi di supporto; conservare anche il modello avanzato.
- **393 — Componenti leggibili.** Riferimenti brevi e selezione del padre per
  riferimento e descrizione; ordine e livelli calcolati automaticamente.
- **394 — Selezioni guidate.** Menu per tipo componente, materiale e lavorazione,
  con descrizioni e codici leggibili, senza richiedere ID del database.
- **395 — Valori proposti.** Costi e tempi non compilati assumono i valori
  correnti dell'anagrafica mostrati nell'anteprima; zero esplicito conservato.
- **396 — Righe aggiuntive.** Ripetere il riferimento per ulteriori materiali o
  lavorazioni, riunendo i dati coerenti del componente e rifiutando ambiguita.

**Implementazione [C].** Due download distinti nella pagina. Il formato semplice
usa una tabella Excel con menu e selezione padre calcolata; colonne facoltative
di costi, tempi e note raggruppate e richiudibili. La prima riga del componente
richiede riferimento, descrizione, tipo e quantita base; nelle successive tali
dati possono restare vuoti. Quantita materiale richiesta quando selezionato.
Scarto e costo fisso vuoti valgono zero, non avendo un default nel lookup.
I componenti vengono importati attivi; ordine e sequenze sono generati.
Materiale duplicato sul componente, lavorazione identica ripetuta, metadati
incoerenti e valori privi della relativa selezione sono segnalati come errori.
Formule operative, gerarchie errate e precisioni SQL non valide restano vietate.
La formula interna di supporto alla selezione padre non e un dato da importare.

La conferma confronta anche l'impronta dei valori normalizzati dell'anteprima:
se cambiano i default effettivamente utilizzati, richiede una nuova anteprima.
Non blocca per un costo di anagrafica cambiato quando nel file e fissato zero.
Normalizzazione verso gli stessi DTO e la stessa transazione del modello
avanzato; nessuna nuova migrazione, versione richiesta sempre 2026112601.

**Database e collaudo.** L'utente ha dichiarato applicato lo script PFW_03 e
confermato il primo controllo della pagina/modello del pacchetto 387–391.
Il collaudo completo dell'importazione e stato interrotto per questa
semplificazione e deve proseguire sul nuovo formato. Nessuna modifica al
database eseguita dall'agente. I test automatici usano repository simulati;
non attestano l'esecuzione sul database o il comportamento interattivo di Excel.
Resta da verificare apertura, espansione tabella e menu in Excel, anteprima,
conferma e corrispondenza della distinta salvata. Nessun commit o push.

**Verifiche locali [C].** Superati 325 test Web, inclusi 11 nuovi casi su
modello, menu, riferimenti padre, raggruppamento, default, zero esplicito,
ambiguita e controllo dei valori fra anteprima e conferma. Validazione del
modello generato con OpenXML SDK 3.1.1: zero errori, dopo aver corretto
l'ordine degli elementi dello stile delle intestazioni nel generatore comune.
Compilazione e test in output temporanei, senza chiudere l'applicazione.

**Correzione successiva al collaudo Excel [C].** L'utente ha segnalato un
avviso di riparazione all'apertura del modello semplificato. Il registro
locale `error304760_01.xml` indica la rimozione di `/xl/tables/table1.xml`.
Sostituita nella formula della colonna calcolata la sintassi abbreviata
`[@...]` con il riferimento strutturato esplicito `[[#This Row],[...]]`,
aggiungendo la relativa asserzione di regressione. Superati nuovamente
325 test Web e validazione OpenXML senza errori. La verifica automatizzata
nell'Excel installato non e stata completata per errore dello strumento
Computer Use; apertura senza riparazione e funzionamento dei menu restano
da confermare con un nuovo download dopo il riavvio dell'applicazione.
Nessuna modifica SQL e nessun commit o push.

**Menu padre, secondo riscontro [C].** Dopo apertura e menu anagrafici
confermati dall'utente, segnalato `#RIF!` nella prima voce dell'elenco padre.
Verificato nel modello scaricato: R2 usava riferimenti A2/B2, mentre la
formula delle nuove righe usava riferimenti strutturati. Il generatore ora
usa la stessa formula strutturata qualificata con il nome della tabella
sia in R2 sia nella definizione della colonna calcolata. Aggiunte asserzioni
che impediscono la divergenza e il ritorno ai riferimenti A2/B2.
Il riscontro nell'Excel dell'utente va ripetuto su un modello nuovo: i file
gia scaricati non vengono modificati dal codice.

**Diciture approvate dall'utente [D].** Nel modello semplificato le prime due
intestazioni diventano **Codice** e **Descrizione**, al posto di Riferimento e
Componente. Aggiornati generatore, formula padre, lettura, errori e istruzioni
[C]. Usare un nuovo download del modello dopo il riavvio dell'applicazione.

**Conferma importazione, riscontro del 27 novembre 2026 [C].** L'utente ha
confermato anteprima e menu. La conferma SQL viene invece rifiutata con falso
conflitto: letture sul database configurato PreventiviProduzione hanno
verificato tre esiti Rifiutata con messaggio "Distinta corrente modificata
durante l importazione", zero nodi importati e zero nodi sulla destinazione
11 dell'articolo prova001. Due letture consecutive via repository C# hanno
restituito la stessa versione di 8 byte. Il trigger installato
TR_DistintaBaseNodi_VersioneDistinta aggiorna VersioneContenuto della testata
durante gli INSERT, cambiando anche la rowversion nella stessa transazione.
Il confronto finale con la versione iniziale provoca percio il rollback.

Predisposto PFW_04_Importazione_Distinta_Trigger.sql, versione 2026112701,
con controllo iniziale e UPDLOCK/HOLDLOCK invariati. Solo l'UPDATE finale
dell'audit usa l'identita della testata gia bloccata, senza confrontare la
rowversion anteriore alle scritture dei trigger. Verifica @@ROWCOUNT,
transazione, log esiti e rifiuto dei duplicati conservati. Nessuna modifica
alle decisioni funzionali, nessuna esecuzione di SQL modificativo da parte
dell'agente; applicazione script e collaudo positivo ancora da confermare.

Verifiche della correzione: 326 test Web superati; ScriptDom senza errori
sul batch esterno e sulla procedura interna, impronta SHA-256 corretta e
guardia iniziale/blocchi verificati. Queste prove non attestano ancora una
conferma d'importazione completata sul database. Nessun commit o push.

**Chiusura collaudo dichiarata dall'utente — 27 novembre 2026 [C].** Dopo
la correzione SQL l'utente ha confermato "ora tutto ok" per la conferma
dell'importazione e "esito ok" per la riapertura della distinta. Il controllo
richiesto comprendeva C02 figlio di C01, materiale e lavorazione su C02,
quantita, tempi e costi corrispondenti all'anteprima. Apertura Excel, menu,
diciture Codice/Descrizione e anteprima erano gia stati confermati.
Il percorso positivo del modello semplificato e quindi collaudato secondo
il riscontro dell'utente; non si tratta di una verifica runtime eseguita
dall'agente. Tale riscontro aggiorna i punti in attesa sopra riportati.
I casi negativi e di concorrenza restano coperti dalle verifiche automatiche
descritte, senza estendere il riscontro utente a prove non dichiarate.
Commit e push del pacchetto richiesti esplicitamente dall'utente.

### 5.36 Importazione Excel Materiali — Decisioni 397–401

**Classificazione:** [D]. Decisioni e implementazione confermate separatamente
dall'utente nella sessione Work del 28 novembre 2026.

- **397 — Modello semplice.** Un foglio operativo Materiali con Codice,
  Descrizione, Tipo materiale, UM, Costo unitario, Gestione acquisto,
  Fornitore e Note. Gli altri fogli contengono istruzioni ed elenchi.
- **398 — Selezioni guidate.** Menu per tipo, UM, gestione acquisto e
  fornitore; riferimenti per codice, senza ID del database.
- **399 — Solo nuovi materiali.** Rifiutare codici gia presenti anche non
  attivi e duplicati nel file; nessun aggiornamento o riattivazione implicita.
- **400 — Anteprima completa.** Mostrare tutti i valori e gli errori per
  foglio/riga/campo, senza scrivere dati applicativi.
- **401 — Conferma unica.** Applicazione dell'intero file in transazione,
  controlli ripetuti e registro dell'esito. Nessuna importazione parziale.

**Implementazione [C].** Collegamento Importa Excel nell'elenco Materiali e
pagina PFW protetta dal permesso Anagrafiche. Foglio Materiali con intestazioni
leggibili, codici trattati come testo, menu su tutte le righe e supporti UM e
Fornitori con descrizioni. Gli elenchi al download includono soltanto attivi;
la conferma ricontrolla quelli correnti nel database.

Campi obbligatori: Codice (50), Descrizione (200), Tipo materiale, UM (10),
Costo unitario e Gestione acquisto. Costo zero esplicito ammesso, nessun
default implicito; massimo 14 cifre intere e 4 decimali senza arrotondamenti.
Virgola o punto decimale, separatori delle migliaia rifiutati. Tipi coerenti
con l'anagrafica: Materia prima, Accessorio, Semilavorato. Gestione acquisto
Si/No; Fornitore facoltativo (30), ammesso solo se gestione acquisto Si;
Note facoltative (500). I materiali inseriti sono attivi.

Catena UI -> IMaterialiImportazioneService -> repository -> SQL. Anteprima
protetta per 20 minuti, legata a file, SHA-256, nome, utente autenticato e
identificativo operazione stabile. La conferma ricontrolla il contenuto; SQL
valida di nuovo nella transazione e rifiuta codici concorrenti, UM/fornitori
non piu attivi, duplicati e riapplicazioni del file. Nessun fallback Sistema.
Gli errori prima della chiamata SQL non scrivono nel registro.

PFW_05_Importazione_Materiali.sql richiede 2026112701 e registra 2026112801,
codice PFW-IMPORT-MATERIALI, richiesto dall'app aggiornata. Nuovi oggetti:
MaterialiImportazioni, indice univoco delle impronte completate, trigger
immutabile, Anagrafiche_Materiali_Importazione_Valida e _Applica.
La validazione usa le collation installate delle tre colonne codice.
sp_getapplock e UPDLOCK/HOLDLOCK conservano i controlli fino al commit;
@@ROWCOUNT deve corrispondere al file. Il fallimento annulla gli inserimenti
e registra Rifiutata con zero materiali, senza modificare esiti precedenti.
Nessun allegato importato, nessuna nuova UM/fornitore e nessun aggiornamento
di materiali esistenti, distinte o valori dei preventivi.

**Verifiche [C].** Compilazione Web senza avvisi/errori. 353 test Web e
102 Data superati (455 totali), con repository simulati: file, decimali,
codici con zeri iniziali, menu/elenchi, validazione, anteprima senza scritture,
autorizzazione, token/file modificato, scadenza, cambio utente e rifiuti.
ScriptDom: quattro batch validi (esterno, due procedure, trigger); SHA-256
del payload verificato. Modello generato: validazione OpenXML senza errori.
Letture sul database configurato PreventiviProduzione hanno confermato tipi,
lunghezze, collation delle colonne coinvolte e versione corrente 2026112701.
Non sono state eseguite scritture o migrazioni sul database dall'agente.
Queste verifiche non attestano applicazione SQL, apertura in Excel o collaudo
runtime della nuova pagina. Nessun commit o push.

**Collaudo da eseguire.** Applicare PFW_05 sul database previsto e riavviare
l'app; verificare modello, menu e codici con zeri iniziali. Importare un
materiale ad acquisto con fornitore e uno senza acquisto/fornitore, controllare
anteprima, conferma e riapertura. Provare codici esistenti/non attivi,
duplicati, UM/fornitore non attivi, costo negativo o oltre precisione,
fornitore senza acquisto, testi oltre limite e formule. Cambiare i dati dopo
l'anteprima e ripetere la conferma; verificare rifiuto integrale e registro.

**Applicazione e collaudo riferiti dall'utente — 30 novembre 2026 [C].**
Confermati script applicato, apertura del modello e menu Excel; anteprima,
conferma e riapertura di mat001 ad acquisto con fornitore F001 e mat002
senza acquisto/fornitore con costo zero. Confermati rifiuti per codici gia
presenti anche disattivati, duplicati nel file, fornitore senza acquisto,
costo vuoto, negativo o con cinque decimali, UM e fornitore inesistenti,
codice oltre 50 caratteri, descrizione oltre 200 e formule operative.
Confermati rifiuti alla conferma per codice creato dopo l'anteprima e per UM
o fornitore disattivati dopo l'anteprima. Confermato il registro con
completamenti e rifiuti a zero materiali, distinguendo gli errori di sola
anteprima non registrati. Il percorso di collaudo richiesto e positivo
secondo le risposte dell'utente; non e una verifica runtime autonoma
dell'agente. Questo esito aggiorna le indicazioni di collaudo pendente sopra.

### 5.37 Importazione Excel Lavorazioni — Decisioni 402–406

**Classificazione:** [D]. Decisioni e implementazione confermate separatamente
dall'utente nella sessione Work del 30 novembre 2026.

- **402 — Foglio unico.** Un foglio operativo Lavorazioni con Codice,
  Descrizione, Interna/Esterna, Costo orario, Setup min, Tempo pezzo min,
  Acquistabile esternamente, Fornitore e Note.
- **403 — Selezioni guidate.** Menu per tipologia, acquisto esterno e
  fornitore, secondo le regole dell'anagrafica e senza ID del database.
- **404 — Solo nuove lavorazioni.** Rifiutare codici presenti anche non
  attivi e duplicati nel file; nessun aggiornamento o riattivazione implicita.
- **405 — Anteprima completa.** Tutti i valori ed errori per riga, controllo
  di costi, tempi e precisioni senza arrotondamenti o scritture.
- **406 — Conferma controllata.** Transazione unica, controlli ripetuti e
  registro esiti; nessun aggiornamento automatico di distinte o preventivi.

**Implementazione [C].** Collegamento Importa Excel nell'elenco Lavorazioni,
pagina PFW con permesso Anagrafiche e tre menu nel modello: Interna/Esterna,
Acquistabile esternamente Si/No, codice fornitore. Ragioni sociali disponibili
nel foglio di supporto; inclusi solo fornitori attivi al download.

Codice obbligatorio (50), Descrizione obbligatoria (150), tipologia obbligatoria
Interna/Esterna. Costi e tempi obbligatori anche se zero, senza default:
Costo orario e Tempo pezzo DECIMAL(18,4), Setup DECIMAL(18,2), tutti non
negativi. Virgola o punto decimale, nessun separatore delle migliaia e nessun
arrotondamento. Controllo lessicale dei decimali prima della conversione C#
per rifiutare anche cifre non nulle oltre la precisione di decimal.
Fornitore facoltativo (30), ammesso solo se Acquistabile esternamente Si;
Note facoltative (500). La regola segue il flag come nell'anagrafica esistente.
Le nuove lavorazioni vengono inserite attive.

UI -> ILavorazioniImportazioneService -> repository -> SQL. Anteprima
senza scritture protetta per 20 minuti, legata a file, SHA-256, nome, utente
autenticato e identificativo operazione stabile. La conferma ricontrolla il
contenuto; SQL rivalida nella transazione secondo la collation installata.
sp_getapplock e UPDLOCK/HOLDLOCK proteggono controlli, codici e fornitori fino
al commit; verifica del conteggio inserito e rollback dell'intero file in
caso di errore. Duplicati, riapplicazioni e fornitori divenuti non attivi
sono rifiutati. Nessun fallback Sistema e nessuna importazione di allegati.

PFW_06_Importazione_Lavorazioni.sql richiede 2026112801 e registra 2026113001,
codice PFW-IMPORT-LAVORAZIONI, ora richiesto dal codice. Nuovi oggetti:
LavorazioniImportazioni, indice univoco delle impronte completate, trigger
immutabile, Anagrafiche_Lavorazioni_Importazione_Valida e _Applica.
Il registro conserva completamenti e rifiuti SQL con zero lavorazioni per
questi ultimi. Gli errori prima della chiamata SQL non scrivono nel registro.
Nessuna modifica alle tabelle esistenti o alle loro righe, nessuna creazione
di fornitori, nessun aggiornamento di distinte, cicli o preventivi.

**Verifiche [C].** Compilazione senza avvisi/errori. Superati 386 test Web
e 122 Data (508 totali), con repository simulati: menu, codici con zeri
iniziali, numeri italiani, zero, vuoti, limiti, precisioni, formule, dati
di conferma protetti, scadenza, cambio utente, errori e autorizzazione.
ScriptDom: quattro batch senza errori (esterno, due procedure, trigger),
impronta SHA-256 verificata. Modello generato: OpenXML senza errori.
Letture sul database configurato hanno confermato lunghezze, tipi e
precisioni effettive delle colonne Lavorazioni e versione 2026112801.
Nessuna esecuzione SQL modificativa da parte dell'agente. Script ancora
da applicare, apertura in Excel e collaudo runtime ancora da eseguire.
Nessun commit o push.

**Collaudo da eseguire.** Dopo PFW_06 e riavvio: verificare modello/menu,
importare una lavorazione interna e una con acquisto esterno e fornitore,
confrontare anteprima e valori salvati. Provare codici presenti anche non
attivi, duplicati, fornitore senza flag, fornitore inesistente/non attivo,
vuoti, valori negativi, precisioni/campi oltre limite e formule. Creare un
codice o disattivare il fornitore dopo l'anteprima; confermare il rifiuto
integrale. Verificare il registro e il blocco della conferma ripetuta.

**Applicazione e collaudo riferiti dall'utente — 30 novembre 2026 [C].**
Confermati script eseguito, apertura del modello e menu; anteprima valida,
conferma e riapertura di una lavorazione interna senza acquisto/fornitore e
una esterna acquistabile con fornitore. Confermata corrispondenza dei valori.
Verificati dall'utente i rifiuti per codici esistenti anche disattivati,
duplicati nel file, fornitore senza flag, costo negativo, setup con tre
decimali, costo orario e tempo pezzo con cinque decimali, setup vuoto,
descrizione oltre 150 caratteri e formule operative. Confermati il rifiuto
integrale per codice creato o fornitore disattivato dopo l'anteprima e il
registro con completamenti e rifiuti a zero lavorazioni. Gli errori di sola
anteprima restano non registrati. Questi riscontri aggiornano il collaudo
pendente sopra descritto e sono dichiarazioni dell'utente, non esecuzioni
runtime autonome dell'agente. Non attestano ulteriori prove non riferite.
L'utente ha richiesto di procedere con commit e push del pacchetto.

### 5.38 Importazione Excel Fornitori — Decisioni 407–411

**Classificazione:** [D]. Decisioni e implementazione confermate separatamente
dall'utente nella sessione Work del 30 novembre 2026.

- **407 — Foglio unico.** Codice, Ragione sociale, Partita IVA, Codice fiscale,
  Indirizzo, CAP, Città, Provincia, Telefono, Email e Referente. Obbligatori
  soltanto Codice e Ragione sociale.
- **408 — Solo nuovi fornitori.** Bloccare codici presenti anche disattivati
  e duplicati nel file; nessun aggiornamento o riattivazione implicita.
- **409 — Controlli coerenti.** Lunghezze e validazione email dell'anagrafica;
  conservazione degli zeri iniziali nei campi testuali.
- **410 — Anteprima completa.** Tutti i valori ed errori per riga, senza
  scritture di dati applicativi.
- **411 — Conferma controllata.** Transazione unica, controlli ripetuti e
  registro esiti; nuovi fornitori attivi e fornitori esistenti invariati.

**Implementazione [C].** Collegamento Importa Excel nell'elenco Fornitori e
pagina PFW protetta dal permesso Anagrafiche. Un foglio operativo Fornitori,
piu Istruzioni, con tutte le colonne in formato testo. Nessun ID richiesto.
Codice obbligatorio (30), Ragione sociale obbligatoria (150); facoltativi
Partita IVA (20), Codice fiscale (20), Indirizzo (150), CAP (10), Città (100),
Provincia (10), Telefono (50), Email (150), Referente (100). Campi facoltativi
vuoti normalizzati a null; nessun troncamento o conversione numerica dei
codici/CAP/dati fiscali/telefono. EmailAddressAttribute come nella maschera
Fornitori; nessuna nuova verifica fiscale o del recapito email.

UI -> IFornitoriImportazioneService -> repository -> SQL. Anteprima senza
scritture, token protetto valido 20 minuti legato a file, SHA-256, nome,
utente autenticato e identificativo stabile dell'operazione. Conferma con
nuova lettura del file e validazione SQL nella transazione. sp_getapplock e
UPDLOCK/HOLDLOCK conservano i controlli sui codici, confrontati secondo la
collation effettiva. Verifica del conteggio inserito e rollback integrale.
Nessun fallback Sistema. Errori di sola anteprima senza registro SQL.

PFW_07_Importazione_Fornitori.sql richiede 2026113001 e registra 2026113002,
codice PFW-IMPORT-FORNITORI, richiesto dal codice aggiornato. Nuovi oggetti:
FornitoriImportazioni, indice univoco delle impronte completate, trigger
immutabile, Anagrafiche_Fornitori_Importazione_Valida e _Applica. SQL ripete
limiti, obbligatorieta, controllo strutturale email e duplicati prima degli
inserimenti. Esiti Completata oppure Rifiutata, con zero fornitori nei rifiuti;
nessuna modifica delle righe preesistenti o creazione di anagrafiche di prova.
Nessun allegato importato e nessuna modifica di materiali, lavorazioni,
ordini, distinte o preventivi. Nessun aggiornamento o riattivazione automatica.

**Verifiche [C].** Compilazione senza avvisi/errori; 411 test Web e 155 Data
superati (566 totali), con repository simulati. Coperti campi e limiti,
email coerente con l'attributo esistente, zeri iniziali, campi facoltativi,
formule anche nelle intestazioni, file invalidi, anteprima senza scritture,
conferma protetta, cambio utente, scadenza, rifiuti e autorizzazione.
ScriptDom: quattro batch validi (esterno, due procedure, trigger); SHA-256
del payload corretto. Modello generato: validazione OpenXML senza errori.
Letture sul database configurato hanno confermato tipi, lunghezze, nullabilita
e collation dei campi Fornitori e versione corrente 2026113001.
Nessuna scrittura SQL o applicazione della migrazione da parte dell'agente.
Il collaudo runtime e l'apertura in Excel restano da eseguire. Nessun commit
o push.

**Collaudo da eseguire.** Applicare PFW_07 e riavviare l'app. Verificare modello,
inserimento con soli campi obbligatori e con tutti i campi, zeri iniziali,
anteprima, conferma e riapertura. Provare codici presenti anche disattivati,
duplicati, obbligatori vuoti, tutti i testi oltre limite, email non valida e
formule. Creare un codice dopo l'anteprima e verificare il rifiuto integrale.
Controllare il registro e il blocco della conferma ripetuta, distinguendo
gli errori di sola anteprima non registrati.

**Riscontro e correzione del formato testo Fornitori [C].** L'utente ha
confermato script eseguito e apertura del modello, poi ha segnalato la perdita
dello zero iniziale digitando il telefono in Excel. Il generatore usava
lo stile predefinito zero per il testo. Ora lo stile Normal resta Generale
e uno stile Testo distinto, con numFmtId 49 e applyNumberFormat esplicito,
e assegnato alle undici colonne e alle celle della prima riga dati vuota.
Anche le righe successive ereditano lo stile Testo della colonna.
I test verificano il riferimento effettivo allo stile delle celle/colonne,
non soltanto la presenza di un formato Testo nel file. Superati 412 test Web;
nessun cambiamento a SQL, schema o logica Data. Serve un nuovo download del
modello dopo la ricompilazione/riavvio. Il riscontro interattivo in Excel
resta da confermare; la correzione non recupera zeri gia persi nei file
compilati. Nessun nuovo script da applicare, nessun commit o push.

**Chiusura collaudo riferita dall'utente — 1 dicembre 2026 [C].** Confermati
script applicato, apertura del modello e correzione della conservazione degli
zeri iniziali. Confermati anteprima, inserimento e riapertura di un fornitore
con soli campi obbligatori e uno completo, con valori coerenti e zeri
iniziali conservati. Confermati rifiuti per codici presenti anche disattivati,
duplicati nel file, email non valida, codice oltre 30 caratteri, ragione
sociale oltre 150 o vuota e formule operative nel telefono. Confermato il
rifiuto integrale del file quando un codice viene creato dopo l'anteprima.
Confermato il registro con completamenti e rifiuti a zero fornitori, esclusi
gli errori di sola anteprima. Questi sono riscontri runtime dichiarati
dall'utente, non verifiche autonome dell'agente, e aggiornano le indicazioni
di collaudo pendente sopra riportate. Non attestano prove ulteriori non
riferite. Ultime verifiche automatiche: 412 test Web e 155 Data superati
(567 totali), con modello OpenXML valido. Commit e push autorizzati
esplicitamente dall'utente dopo il collaudo.

### 5.39 Importazione Excel Clienti — Decisioni 412–416

**Classificazione:** [D]. Decisioni e implementazione confermate separatamente
dall'utente nella sessione Work del 1 dicembre 2026.

- **412 — Foglio unico.** Codice, Ragione sociale, Partita IVA, Codice fiscale,
  Indirizzo, CAP, Città, Provincia, Telefono ed Email. Obbligatori soltanto
  Codice e Ragione sociale.
- **413 — Solo nuovi clienti.** Bloccare codici esistenti, anche disattivati,
  e duplicati nel file; nessun aggiornamento o riattivazione implicita.
- **414 — Controlli coerenti.** Lunghezze e validazione email dell'anagrafica,
  formato Testo esplicito per conservare gli zeri iniziali.
- **415 — Anteprima completa.** Tutti i valori ed errori per riga senza
  scrivere dati applicativi.
- **416 — Conferma controllata.** Transazione unica, controlli ripetuti e
  registro esiti; nuovi clienti attivi senza modificare clienti o documenti
  esistenti.

**Implementazione [C].** Collegamento Clienti -> Importa Excel, mantenendo
il componente intestazione esistente. Nuova pagina PFW protetta dal permesso
Clienti, coerente con la cartella /Clienti. DTO/contratti in Core.Clienti e
repository/servizio in Data.Clienti. Catena UI -> IClientiImportazioneService
-> repository -> SQL; nessuna dipendenza dal permesso Anagrafiche.

Modello con un foglio operativo Clienti e Istruzioni, dieci colonne e prima
riga vuota con stile Testo distinto (numFmtId 49 e applyNumberFormat),
esteso come formato di colonna alle righe successive. Codice obbligatorio
(30), Ragione sociale obbligatoria (150); facoltativi Partita IVA (20),
Codice fiscale (20), Indirizzo (150), CAP (10), Città (100), Provincia (10),
Telefono (50), Email (150). Campi vuoti normalizzati a null; conservati gli
zeri iniziali, nessun troncamento o controllo fiscale aggiuntivo. Email
validata tramite EmailAddressAttribute come nell'anagrafica Clienti.

Anteprima senza scritture protetta per 20 minuti e legata a file, SHA-256,
nome, utente autenticato e identificativo stabile. La conferma ricontrolla
il contenuto; SQL rivalida obbligatorieta, lunghezze, email e codici secondo
la collation installata. sp_getapplock e UPDLOCK/HOLDLOCK conservano i
controlli fino al commit; conteggio inserimenti verificato e rollback
integrale in caso di errore. Nessun fallback Sistema o importazione allegati.

PFW_08_Importazione_Clienti.sql richiede 2026113002 e registra 2026120101,
codice PFW-IMPORT-CLIENTI, ora richiesto dal codice aggiornato. Nuovi oggetti:
ClientiImportazioni, indice univoco delle impronte completate, trigger
immutabile, Clienti_Importazione_Valida e Clienti_Importazione_Applica.
Esiti Completata oppure Rifiutata, questi ultimi con zero clienti; errori
di sola anteprima senza registrazioni. La tabella Clienti esistente non ha
UtenteCreazione/UtenteModifica: non vengono aggiunti campi; l'autore resta
tracciato nel registro dell'importazione. L'inserimento valorizza i campi
esistenti Attivo, DataCreazione e DataModifica. Nessuna modifica di righe
preesistenti, richieste, campionature, articoli o preventivi.

**Verifiche [C].** Compilazione senza avvisi/errori. 438 test Web e 187 Data
superati (625 totali), con repository simulati: campi, limiti, email, zeri
iniziali, stile Testo effettivo, facoltativi, formule, intestazioni/file
errati, anteprima senza scritture, token/file modificati, scadenza, cambio
utente, rifiuti e policy Clienti. ScriptDom: quattro batch validi (esterno,
due procedure e trigger); SHA-256 verificato. Modello OpenXML senza errori.
Letture sul database configurato hanno confermato campi, tipi, lunghezze,
nullabilita e collation effettive di Clienti, assenza dei campi utente della
testata e versione corrente 2026113002. Nessuna scrittura SQL o applicazione
della migrazione da parte dell'agente. Collaudo runtime e apertura in Excel
ancora da eseguire; nessun commit o push.

**Collaudo da eseguire.** Dopo PFW_08 e riavvio: modello e zeri iniziali;
anteprima, conferma e riapertura di un cliente minimo e uno completo.
Verificare codici presenti anche disattivati, duplicati nel file, email
errata, obbligatori vuoti, limiti e formule. Creare un codice dopo
l'anteprima e verificare il rifiuto integrale. Controllare registro e
conferma ripetuta, distinguendo gli errori di sola anteprima non registrati.

**Aggiornamento collaudo, 01/12/2026.** L'utente ha dichiarato applicato
lo script PFW_08 e comunicato esito positivo dei collaudi guidati
dell'importazione Clienti, inclusi registro e casi di rifiuto. Sono riscontri
runtime riferiti dall'utente, non nuove verifiche dirette del database
da parte dell'agente.

**Correzione layout elenco Clienti, 01/12/2026.** Su richiesta dell'utente,
prima di commit e push: griglia collegata agli stili tabella PFW e Bootstrap
gia caricati, scorrimento orizzontale su schermi stretti, spaziatura delle
azioni e colonne, rimozione dei pannelli duplicati di intestazione e filtri.
Importa Excel e Nuovo Cliente sono riuniti nell'intestazione. Il componente
griglia condiviso conserva dati e azioni esistenti. Compilazione Web in
output temporaneo completata con zero avvisi e zero errori; verifica visiva
runtime della correzione ancora da eseguire. Nessuna modifica SQL per il
layout; commit e push non eseguiti.

## 6. Implementazioni e proposte non promosse a decisioni

### 6.1 Implementazioni documentate [C]

Restano descrizioni dell’implementazione:

- versione .NET e dipendenze correnti dei quattro progetti;
- collocazione attuale dei servizi e dei contratti;
- accesso diretto ai repository da diversi PageModel;
- organizzazione fisica dello storage;
- associazione degli allegati mediante `Entita` e `IdEntita`;
- gerarchia operativa dei preventivi;
- associazione di materiali e lavorazioni mediante riga e nodo distinta;
- formule presenti nelle stored procedure;
- comportamenti correnti di eliminazione e disattivazione;
- stato dei moduli e presenza di pagine dimostrative;
- assenza di progetti di test automatizzati nella baseline documentata.

La loro presenza nella documentazione non ne costituisce approvazione funzionale generale.

### 6.2 Proposte ancora da valutare [P]

Restano proposte, fra le altre:

- estensione dei servizi applicativi a tutti i flussi;
- revisione della collocazione dei contratti;
- consolidamento di Partial, ViewComponent e TagHelper;
- associazione univoca dei materiali e delle lavorazioni al componente;
- regole complete di ricalcolo e propagazione dei totali;
- comportamento delle varianti;
- gestione dei fallimenti fra filesystem e SQL Server;
- conversione tipizzata dei parametri;
- strategia di test e verifica;
- regole operative contrassegnate `[P]` in `AGENTS.md`.

L’approvazione della pubblicazione di un documento non promuove automaticamente queste proposte a decisioni `[D]`.

## 7. Struttura proposta per le future aggiunte

**[P]** Utilizzare identificativi stabili e progressivi, senza rinumerare le decisioni esistenti e senza riutilizzare identificativi storici.

**[P]** Per ogni nuova voce utilizzare questa struttura:

```
### DA-NNN — Titolo

**Classificazione:** [D] oppure [P].
**Stato:** approvata / proposta / superata.
**Data di approvazione:** indicare solo se nota; altrimenti
“non documentata” o “non applicabile”.
**Fonte dell’approvazione:** riferimento verificabile, se disponibile.

**Contesto**

Problema o esigenza che motiva la voce.

**Decisione [D] oppure proposta [P]**

Testo preciso, con ambito ed eventuali eccezioni.

**Relazioni**

Decisioni collegate ed eventuale decisione sostituita.

**Riscontri [C]**

Stato dell’implementazione, fonte e riferimento temporale.
Non dichiarare implementata una decisione soltanto perché approvata.

**Punti aperti [P]**

Questioni non ancora approvate o attività da valutare.
```

**[P]** Quando una decisione viene sostituita, conservarne il contenuto storico e collegarla alla nuova decisione, evitando cancellazioni o riscritture retroattive del significato.

**[P]** Prima di aggiungere una voce, verificare se il contenuto è già coperto da una decisione esistente. Utilizzare rimandi per i contenuti coincidenti e nuove voci soltanto per disposizioni distinte.

**[D]** La registrazione delle nuove approvazioni e la distinzione fra decisioni, implementazioni e proposte restano disciplinate da DA-020.
