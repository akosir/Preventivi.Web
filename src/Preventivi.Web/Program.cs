
using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Preventivi.Core.Allegati.Storage;
using Preventivi.Core.Anagrafiche;
using Preventivi.Core.Campionature;
using Preventivi.Core.Clienti;
using Preventivi.Core.Database;
using Preventivi.Core.ParametriSistema;
using Preventivi.Core.Preventivi;
using Preventivi.Core.Preventivi.Eliminazione;
using Preventivi.Core.RichiesteClienti;
using Preventivi.Core.Sicurezza;
using Preventivi.Data.Allegati;
using Preventivi.Data.Anagrafiche;
using Preventivi.Data.Campionature;
using Preventivi.Data.Clienti;
using Preventivi.Data.Comune;
using Preventivi.Data.ParametriSistema;
using Preventivi.Data.Preventivi;
using Preventivi.Data.RichiesteClienti;
using Preventivi.Data.Sicurezza;
using Preventivi.Web.Database;
using Preventivi.Web.Services;
using Preventivi.Web.Sicurezza;
using Preventivi.Web.UI.ModelBinding;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddRazorPages(options =>
        AutorizzazioneApplicazione.ConfiguraPagine(options))
    .AddMvcOptions(options =>
    {
        options.ModelBinderProviders.Insert(
            0,
            new FlexibleDecimalModelBinderProvider());
        options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(
            _ => "Inserire un numero valido.");
    });

var culturaItaliana = CultureInfo.GetCultureInfo("it-IT");
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(culturaItaliana);
    options.SupportedCultures = [culturaItaliana];
    options.SupportedUICultures = [culturaItaliana];
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
        AutorizzazioneApplicazione.ConfiguraCookie(
            options,
            builder.Configuration.GetValue<bool?>(
                "Sicurezza:RichiediHttpsCookie")
            ?? !builder.Environment.IsDevelopment()));

builder.Services.AddAuthorization(options =>
    AutorizzazioneApplicazione.ConfiguraPolicy(
        options,
        builder.Environment.IsDevelopment()));

var connectionString =
    builder.Configuration.GetConnectionString("PreventiviDb")
    ?? throw new InvalidOperationException(
        "Connection string 'PreventiviDb' non configurata.");

builder.Services.AddSingleton(
    new SqlConnectionFactory(connectionString));

builder.Services.AddSingleton<
    IVerificatoreVersioneDatabase,
    VerificatoreVersioneDatabase>();
builder.Services.AddSingleton<StatoSchemaDatabaseApplicazione>();

builder.Services.AddScoped<DatabaseExecutor>();

builder.Services.AddScoped<
    IAnagraficheBaseRepository,
    AnagraficheBaseRepository>();

builder.Services.AddScoped<
    IAnagraficheProduttiveRepository,
    AnagraficheProduttiveRepository>();

builder.Services.AddScoped<
    IArticoloRepository,
    ArticoloRepository>();

builder.Services.AddScoped<IFornitoreRepository, FornitoreRepository>();
builder.Services.AddScoped<global::Preventivi.Core.OrdiniFornitori.IOrdineFornitoreRepository,
    global::Preventivi.Data.OrdiniFornitori.OrdineFornitoreRepository>();
builder.Services.AddScoped<global::Preventivi.Core.OrdiniFornitori.IGenerazioneOrdiniFornitoriRepository,
    global::Preventivi.Data.OrdiniFornitori.GenerazioneOrdiniFornitoriRepository>();

builder.Services.AddScoped<
    IModelloCicloRepository,
    ModelloCicloRepository>();

builder.Services.AddScoped<
    IDistintaBaseRepository,
    DistintaBaseRepository>();

builder.Services.AddScoped<
    IDistintaBaseApplicationService,
    DistintaBaseApplicationService>();

builder.Services.AddScoped<
    IDistintaBaseReportService,
    DistintaBaseReportService>();
builder.Services.AddSingleton<DistintaBasePdfGenerator>();
builder.Services.AddSingleton<DistintaBaseExcelService>();
builder.Services.AddSingleton<ArticoliExcelService>();
builder.Services.AddSingleton<MaterialiExcelService>();
builder.Services.AddSingleton<LavorazioniExcelService>();
builder.Services.AddSingleton<FornitoriExcelService>();
builder.Services.AddSingleton<ClientiExcelService>();
builder.Services.AddScoped<IClientiImportazioneRepository, ClientiImportazioneRepository>();
builder.Services.AddScoped<IClientiImportazioneService, ClientiImportazioneService>();
builder.Services.AddScoped<IFornitoriImportazioneRepository, FornitoriImportazioneRepository>();
builder.Services.AddScoped<IFornitoriImportazioneService, FornitoriImportazioneService>();
builder.Services.AddScoped<ILavorazioniImportazioneRepository, LavorazioniImportazioneRepository>();
builder.Services.AddScoped<ILavorazioniImportazioneService, LavorazioniImportazioneService>();
builder.Services.AddScoped<IMaterialiImportazioneRepository, MaterialiImportazioneRepository>();
builder.Services.AddScoped<IMaterialiImportazioneService, MaterialiImportazioneService>();
builder.Services.AddScoped<IArticoliImportazioneRepository, ArticoliImportazioneRepository>();
builder.Services.AddScoped<IArticoliImportazioneService, ArticoliImportazioneService>();

builder.Services.AddScoped<
    IPreventivoRepository,
    PreventivoRepository>();

builder.Services.AddScoped<
    IModelloPreventivoRepository,
    ModelloPreventivoRepository>();

builder.Services.AddScoped<
    IPreventivoEliminazioneRepository,
    PreventivoEliminazioneRepository>();

builder.Services.AddScoped<
    IPreventivoEliminazioneService,
    PreventivoEliminazioneService>();

builder.Services.AddScoped<
    IRichiestaClienteRepository,
    RichiestaClienteRepository>();

builder.Services.AddScoped<
    IRichiestaClienteApplicationService,
    RichiestaClienteApplicationService>();

builder.Services.AddScoped<
    ICampionaturaRepository,
    CampionaturaRepository>();

builder.Services.AddScoped<
    ICampionaturaApplicationService,
    CampionaturaApplicationService>();

builder.Services.AddScoped<
    global::Preventivi.Core.Clienti.IClienteRepository,
    global::Preventivi.Data.Clienti.ClienteRepository>();

builder.Services.Configure<StorageOptions>(
    builder.Configuration.GetSection(StorageOptions.SectionName));

builder.Services.AddScoped<
    IAllegatoStorageService,
    AllegatoStorageService>();

builder.Services.AddScoped<
    global::Preventivi.Core.Allegati.IAllegatoRepository,
    global::Preventivi.Data.Allegati.AllegatoRepository>();

builder.Services.AddScoped<
    IParametriSistemaRepository,
    ParametriSistemaRepository>();

builder.Services.AddScoped<
    IUtenteAccessoRepository,
    UtenteAccessoRepository>();

builder.Services.AddScoped<IPasswordHasher<UtenteAccesso>, PasswordHasher<UtenteAccesso>>();
builder.Services.AddScoped<AutenticazioneApplicazioneService>();
builder.Services.AddScoped<PasswordAdminInitializer>();
builder.Services.AddScoped<IGestioneUtentiRepository, GestioneUtentiRepository>();
builder.Services.AddScoped<GestioneUtentiApplicationService>();
builder.Services.AddScoped<SessioneApplicazioneEvents>();

builder.Services.AddScoped<
    global::Preventivi.Core.Allegati.Application.IAllegatoApplicationService,
    global::Preventivi.Data.Allegati.AllegatoApplicationService>();



var app = builder.Build();

var statoSchemaDatabase =
    app.Services.GetRequiredService<StatoSchemaDatabaseApplicazione>();
var schemaLogger = app.Services
    .GetRequiredService<ILoggerFactory>()
    .CreateLogger("SchemaDatabase");

try
{
    var verificatore =
        app.Services.GetRequiredService<IVerificatoreVersioneDatabase>();
    var stato = await verificatore.VerificaAsync();
    statoSchemaDatabase.Aggiorna(stato);

    if (!stato.Operativo)
    {
        schemaLogger.LogCritical(
            "Schema database non compatibile. Installata: {Installata}; supportata: {Supportata}; stato: {Stato}.",
            stato.VersioneInstallata,
            stato.VersioneSupportata,
            stato.Compatibilita);
    }
}
catch (Exception exception)
{
    statoSchemaDatabase.Aggiorna(StatoSchemaDatabase.NonDisponibile());
    schemaLogger.LogError(
        exception,
        "Verifica della versione database non riuscita.");
}

if (args.Contains(
    "--inizializza-password-admin",
    StringComparer.OrdinalIgnoreCase))
{
    if (!statoSchemaDatabase.Stato.Operativo)
    {
        throw new InvalidOperationException(
            statoSchemaDatabase.Stato.MessaggioUtente);
    }

    await using var scope = app.Services.CreateAsyncScope();
    var initializer = scope.ServiceProvider.GetRequiredService<PasswordAdminInitializer>();
    await initializer.EseguiAsync();
    return;
}

// Configure the HTTP request pipeline.
app.UseRequestLocalization();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseMiddleware<ControlloSchemaDatabaseMiddleware>();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets()
   .AllowAnonymous();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
