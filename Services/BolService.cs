using Microsoft.Extensions.Configuration;
using System.IO;


namespace InventoryManagement.Wpf.Services;

public interface IBolService
{
    string RootFolder { get; }
    string GetDatedFolder();
}

public sealed class BolService : IBolService
{
    public string RootFolder { get; }

    public BolService(IConfiguration config)
    {
        RootFolder = config["BolStorage:RootFolder"] ?? @"\\OFFICE-SERVER\InventoryManagementFiles\BOL";
    }

    public string GetDatedFolder()
    {
        // Example: \\SERVER\Share\BOL\2025\12\26
        var now = DateTime.Now;
        return Path.Combine(RootFolder, now.Year.ToString("0000"), now.Month.ToString("00"), now.Day.ToString("00"));
    }
}
