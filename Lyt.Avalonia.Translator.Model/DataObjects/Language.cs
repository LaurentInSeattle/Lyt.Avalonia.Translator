namespace Lyt.Avalonia.Translator.Model.DataObjects;

public sealed class Language(
    string cultureKey, string languageKey,
    string englishName, string localName,
    string primaryFlag, string? secondaryFlag = null)
{
    public static readonly string DefaultCultureKey = "en-US";

    public static readonly Language Default =
        new(DefaultCultureKey, "en", "English", "English", "United_Kingdom", "Canada");

    public static readonly Dictionary<string, Language> Languages = new()
    {
        // TODO: Some culture keys possibly incorrect, verify 

        // Verified 
        {  DefaultCultureKey , Default },
        {  "fr-FR" , new Language( "fr-FR", "fr", "French", "Français", "France", "Quebec") },
        {  "it-IT" , new Language( "it-IT", "it", "Italian", "Italiano", "Italy", "San_Marino") },
        {  "es-ES" , new Language( "es-ES", "es", "Spanish", "Español", "Spain", "Mexico") },
        {  "uk-UA" , new Language( "uk-UA", "uk", "Ukrainian", "Українська мова", "Ukraine") },
        {  "jp-JP" , new Language( "jp-JP", "ja", "Japanese", "日本語", "Japan") },
        {  "bg-BG" , new Language( "bg-BG", "bg", "Bulgarian", "Български език", "Bulgaria") },
        {  "el-GR" , new Language( "el-GR", "el", "Greek", "Ελληνικά", "Greece", "Cyprus") },
        {  "da-DA" , new Language( "da-DA", "da", "Danish", "Dansk", "Denmark") },
        {  "nl-NL" , new Language( "nl-NL", "nl", "Dutch", "Hollands", "Netherlands") },
        {  "de-DE" , new Language( "de-DE", "de", "German", "Deutsch", "Germany", "Austria") },
        {  "ka-GE" , new Language( "ka-GE", "ka", "Georgian", "ქართული ენა", "Georgia") },
        {  "pl-PL" , new Language( "pl-PL", "pl", "Polish", "Polski", "Poland") },
        {  "pt-PT" , new Language( "pt-PT", "pt-PT", "Portuguese", "Português", "Portugal", "Brazil") },
        {  "ro-RO" , new Language( "ro-RO", "ro", "Romanian", "Românesc", "Romania", "Moldova") },
        {  "cs-CS" , new Language( "cs-CS", "cs-CS", "Czech", "Čeština", "Czech") },
        {  "zh-CN" , new Language( "zh-CN", "zh-Hans", "Chinese (Simplified)", "簡體 中文", "China") },
        {  "zh-TW" , new Language( "zh-TW", "zh-Hant", "Chinese (Traditional)", "繁體 中文", "Taiwan") },
        {  "hi-IN" , new Language( "hi-IN", "hi", "Hindi", "हिन्दी", "India") },
        {  "bn-BD" , new Language( "bn-BD", "bn", "Bengali", "বাঙ্গালী", "Bangladesh") },
        {  "hu-HU" , new Language( "hu-HU", "hu", "Hungarian", "Magyar", "Hungary") },
        {  "ko-KO" , new Language( "ko-KO", "ko", "Korean", "한국인 - 조선어", "South_Korea", "North_Korea") },
        {  "th-TH" , new Language( "th-TH", "th", "Thai", "ภาษาไทย", "Thailand") },
        {  "vi-VI" , new Language( "vi-VI", "vi", "Vietnamese", "Việt Nam", "Vietnam") },

        // TODO: Add more definitions here and provide flags 
        // For flags, see: https://en.wikipedia.org/wiki/List_of_national_flags_of_sovereign_states

        // Not supported by Libre 
        {  "hy-AM" , new Language( "hy-AM", "hy-AM", "Armenian", "Հայերէն", "Armenia") },
    };

    public string CultureKey { get; private set; } = cultureKey;

    public string LanguageKey { get; private set; } = languageKey;

    public string EnglishName { get; private set; } = englishName;

    public string LocalName { get; private set; } = localName;

    public string PrimaryFlag { get; private set; } = primaryFlag;

    public string? SecondaryFlag { get; set; } = secondaryFlag;

    public static Language FromCultureKey(string cultureKey)
    {
        if (Languages.TryGetValue(cultureKey, out var language))
        {
            if (language is not null)
            {
                return language;
            }
        }

        throw new ArgumentException("Unsupported Culture");
    }

    #region Google Keys 

    /*

    Only the ones not yet in our Language list 
    
    private static readonly Dictionary<string, string> Languages =
    new()
    {
            {"af", "Afrikaans"},
            {"sq", "Albanian"},
            {"hy", "Armenian"},
            {"eu", "Basque"},
            {"ca", "Catalan"},
            {"hr", "Croatian"},
            {"cs", "Czech"},
            {"eo", "Esperanto"},
            {"et", "Estonian"},
            {"tl", "Filipino"},
            {"fi", "Finnish"},
            {"gl", "Galician"},
            {"gu", "Gujarati"},
            {"ht", "Haitian Creole"},
            {"is", "Icelandic"},
            {"id", "Indonesian"},
            {"ga", "Irish"},
            {"kn", "Kannada"},
            {"km", "Khmer"},
            {"lo", "Lao"},
            {"la", "Latin"},
            {"lv", "Latvian"},
            {"lt", "Lithuanian"},
            {"mk", "Macedonian"},
            {"ms", "Malay"},
            {"mt", "Maltese"},
            {"no", "Norwegian"},
            {"fa", "Persian"},
            {"sr", "Serbian"},
            {"sk", "Slovak"},
            {"sl", "Slovenian"},
            {"sw", "Swahili"},
            {"sv", "Swedish"},
            {"ta", "Tamil"},
            {"te", "Telugu"},
            {"ur", "Urdu"},
            {"cy", "Welsh"},
    };

    Right to Left
            {"yi", "Yiddish"}  ( ??? ) 
            {"iw", "Hebrew"},
            {"ar", "Arabic"},

    Banned
            {"az", "Azerbaijani"},
            {"be", "Belarusian"},
            {"ru", "Russian"},
            {"tr", "Turkish"},
    
    */
    #endregion Google Keys 

}
