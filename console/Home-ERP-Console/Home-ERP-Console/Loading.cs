using System.Net;

namespace Home_ERP_Console;
using System.IO;
using Microsoft.Data.Sqlite;

public class Loading
{
    private const string FilePath = @"C:\HomeERP\bin\config";

    public void StartLoading()
    {
        if (File.Exists(FilePath))
        {
            Console.WriteLine("Loading Configuration Data");
        }
        else
        {
            Console.WriteLine("Running New Configuration Setup");
            ConfigurationSetUp config = new ConfigurationSetUp();
            config.ConfigSetup();
        }

    }
    
    
}