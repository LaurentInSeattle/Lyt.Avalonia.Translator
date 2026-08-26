// #define LYT_ONLY_DEBUG

namespace Lyt.Translator.Cli;

using Lyt.Translator.Service.Google;

internal class Program
{
    // If main is made async, it must return a Task  
    static async Task Main(string[] args)
    {
        System.Console.WriteLine("Welcome to Lyt.Translator! Loading...");
        System.Console.WriteLine("Current directory: " + Environment.CurrentDirectory);
        await Run(args);
    }

    static async Task Run(string[] args)
    {
        try
        {
            var translator = new Translator();
            translator.Initialize();
#if LYT_ONLY_DEBUG
            string[] debugArgs = 
                [
                    @"C:\Users\Laurent\source\repos\Lyt.PhotoPostPro\Tools\PppLanguages.json"
                ];
            await translator.RunAsync(debugArgs);
#else
            await translator.RunAsync(args);
#endif
            await Task.Delay(50);
            await translator.Shutdown();
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Exception thrown: \n\n" + ex.ToString());
        }
    }
}

/*
  
    "FolderPath": "..\\Lyt.PhotoPostPro\\Assets\\Languages",

   "FolderPath": "C:\\Users\\Laurent\\source\\repos\\Lyt.PhotoPostPro\\Lyt.PhotoPostPro\\Assets\\Languages",
C:\Users\Laurent\source\repos\Lyt.PhotoPostPro\Tools

*/