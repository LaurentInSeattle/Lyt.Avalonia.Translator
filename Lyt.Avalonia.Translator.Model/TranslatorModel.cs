namespace Lyt.Avalonia.Translator.Model;

using static FileManagerModel;


[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(TranslatorModel))]
[JsonSerializable(typeof(Project))]
public partial class AppJsonContext : JsonSerializerContext
{
}

public sealed partial class TranslatorModel : ModelBase
{
    public const string DefaultLanguage = "it-IT";
    private const string TranslatorModelFilename = "TranslatorData";

    private static readonly TranslatorModel DefaultData =
        new()
        {
            Language = DefaultLanguage,
            IsFirstRun = true,
            Providers =
            [
                new Provider(ProviderKey.Google, "Google Translate"),
            ],
            Projects = [],
        };

    private readonly FileManagerModel fileManager;
    private readonly TranslatorService translatorService;
    private readonly Lock lockObject = new();
    private readonly FileId modelFileId;

    private readonly Dictionary<string, Dictionary<string, string>> targetDictionaries;
    private readonly Dictionary<string, Dictionary<string, string>> verifiedTargetDictionaries;
    private readonly Dictionary<string, Dictionary<string, string>> needTranslationDictionaries;
    private readonly Dictionary<string, int> missingEntries;
    private Dictionary<string, string> sourceDictionary;

    private bool isReadyToRun;
    private bool abortRequested;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
    public TranslatorModel() : base(null)
    {
        this.modelFileId = new FileId(Area.User, Kind.Json, TranslatorModel.TranslatorModelFilename);
        // Do not inject the FileManagerModel instance:
        // => a parameter-less ctor is required for Deserialization 
        // Empty CTOR required for deserialization 
        this.ShouldAutoSave = false;
    }
#pragma warning restore CS8625 
#pragma warning restore CS8618

    public TranslatorModel(
        FileManagerModel fileManager,
        TranslatorService translatorService,
        ILogger logger) : base(logger)
    {
        this.fileManager = fileManager;
        this.translatorService = translatorService;
        this.modelFileId = new FileId(Area.User, Kind.Json, TranslatorModel.TranslatorModelFilename);
        this.ShouldAutoSave = true;

        this.sourceDictionary = [];
        this.targetDictionaries = [];
        this.verifiedTargetDictionaries = [];
        this.needTranslationDictionaries = [];
        this.missingEntries = [];
    }

    ~TranslatorModel()
    {
        NetworkChange.NetworkAvailabilityChanged -= this.OnNetworkAvailabilityChanged;
    }

    public override async Task Initialize()
    {
        this.IsInitializing = true;
        await this.Load();
        this.IsInitializing = false;
        this.IsDirty = false;
    }

    public override async Task Shutdown()
    {
        if (this.IsDirty)
        {
            await this.Save();
        }
    }

    public Task Load()
    {
        try
        {
            if (!this.fileManager.Exists(this.modelFileId))
            {
                this.fileManager.Save(this.modelFileId, TranslatorModel.DefaultData, AppJsonContext.Default.TranslatorModel);
            }

            TranslatorModel model = this.fileManager.Load<TranslatorModel>(this.modelFileId, AppJsonContext.Default.TranslatorModel);

            // Copy all properties with attribute [JsonRequired]
            base.CopyJSonRequiredProperties<TranslatorModel>(model);


            // Check Internet by send a fire and forget ping request to Azure 
            this.IsInternetConnected = false;
            _ = this.Ping();
            NetworkChange.NetworkAvailabilityChanged += this.OnNetworkAvailabilityChanged;

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            string msg = "Failed to load Model from " + this.modelFileId.Filename;
            this.Logger.Fatal(msg);
            throw new Exception("", ex);
        }
    }

    public override Task Save()
    {
        // Null check is needed !
        // If the File Manager is null we are currently loading the model and activating properties on a second instance 
        // causing dirtyness, and in such case we must avoid the null crash and anyway there is no need to save anything.
        if (this.fileManager is not null)
        {
#if DEBUG 
            if (this.fileManager.Exists(this.modelFileId))
            {
                this.fileManager.Duplicate(this.modelFileId);
            }
#endif // DEBUG 

            this.fileManager.Save(this.modelFileId, this, AppJsonContext.Default.TranslatorModel);

#if DEBUG 
            try
            {
                string path = this.fileManager.MakePath(this.modelFileId);
                var fileInfo = new FileInfo(path);
                if (fileInfo.Length < 256)
                {
                    // if (Debugger.IsAttached) { Debugger.Break(); }
                    this.Logger.Warning("Model file is too small!");
                }
            }
            catch (Exception ex)
            {
                if (Debugger.IsAttached) { Debugger.Break(); }
                Debug.WriteLine(ex);
            }
#endif // DEBUG 

            base.Save();
        }

        return Task.CompletedTask;
    }

    private const int PingTimeout = 12_000;
    private const string PingHost = "www.bing.com";

    private void OnNetworkAvailabilityChanged(object? sender, NetworkAvailabilityEventArgs e)
        => _ = this.Ping(); // Fire and forget 

    private async Task Ping()
    {
        void Trouble(Exception ex)
        {
            string message = ex.Message + "\n" + ex.ToString();
            Debug.WriteLine(message);
            this.Logger.Warning(message);
            this.IsInternetConnected = false;
        }

        try
        {
            using Ping ping = new();
            PingReply reply = await ping.SendPingAsync(PingHost, PingTimeout);
            this.IsInternetConnected = (reply is { Status: IPStatus.Success });
            string message = this.IsInternetConnected ? "Service is available." : "No internet or server down";
            Debug.WriteLine(message);
            if (this.IsInternetConnected)
            {
                this.Logger.Info(message);
            }
            else
            {
                this.Logger.Warning(message);
            }
        }
        catch (PingException pex)
        {
            if (pex.InnerException is SocketException sex)
            {
                if (sex.SocketErrorCode == SocketError.NoData)
                {
                    // Stupid Azure does not Ping properly, assumes connected in this case
                    this.IsInternetConnected = true;
                    string message = "Service is available.";
                    Debug.WriteLine(message);
                    this.Logger.Info(message);
                    return;
                }
            }

            Trouble(pex);
        }
        catch (Exception ex)
        {
            Trouble(ex);
        }
        finally
        {
            this.PingComplete = true;
        }
    }

    public void SelectLanguage(string languageKey)
        // Dont use localizer here as it is dependant on Avalonia 
        // this.localizer.SelectLanguage(languageKey);
        => this.Language = languageKey;


    public static bool CreateResourceFile(
        ResourceFormat resourceFormat, string destinationPath, Dictionary<string, string> dictionary)
    {
        return resourceFormat switch
        {
            ResourceFormat.Axaml => AxamlParserWriter.CreateResourceFile(destinationPath, dictionary),
            ResourceFormat.Resx => ResxParserWriter.CreateResourceFile(destinationPath, dictionary),
            _ => throw new ArgumentException(null, nameof(resourceFormat)),
        };
    }

    public static Tuple<bool, Dictionary<string, string>> ParseResourceFile(
        ResourceFormat resourceFormat, string sourcePath)
    {
        return resourceFormat switch
        {
            ResourceFormat.Axaml => AxamlParserWriter.ParseResourceFile(sourcePath),
            ResourceFormat.Resx => ResxParserWriter.ParseResourceFile(sourcePath),
            _ => throw new ArgumentException(null, nameof(resourceFormat)),
        };
    }
}
