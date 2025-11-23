using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

class OpenWebpage
{
    static void Main(string[] args)
    {
        string url = "https://www.tesla.com/nl";

        if (args.Length > 0)
        {
            url = args[0];
        }

        Console.WriteLine($"Opening: {url}");

        try
        {
            OpenUrl(url);
            Console.WriteLine("Webpage opened successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error opening webpage: {ex.Message}");
        }
    }

    static void OpenUrl(string url)
    {
        // Add protocol if missing
        if (!url.StartsWith("http://") && !url.StartsWith("https://"))
        {
            url = "https://" + url;
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            Process.Start("xdg-open", url);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            Process.Start("open", url);
        }
    }
}
