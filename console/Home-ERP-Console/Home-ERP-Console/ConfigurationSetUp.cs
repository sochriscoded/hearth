namespace Home_ERP_Console;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Collections.Generic;
using System.Text;
/*
TODO: Finish building db schema
    Finish user set up process
    generate config file
    start building 
 */
public class ConfigurationSetUp
{
    private const string BASE_PATH = @"C:\HomeERP\data";
    private readonly string _dbPath;
    private readonly string _connectionString;

    public ConfigurationSetUp()
    {
        _dbPath = Path.Combine(BASE_PATH, "database.db");
        _connectionString = $"Data Source={_dbPath}";
    }
    public void ConfigSetup()
    {
        bool exitWhile = false;
        do
        {
            Console.WriteLine("Would you like to set up a local application? Y N or H (for help)");
            char key = Console.ReadKey().KeyChar;
            Console.Write('\n');
            if (key == 'Y' || key == 'y')
            {
                Console.WriteLine("Setting up local application");
                exitWhile = true;
            }
            else if (key == 'N' || key == 'n')
            {
                Console.WriteLine("Setting up database connection");
                exitWhile = true;
            }
            else if (key == 'H' || key == 'h')
            {
                Console.WriteLine("Help");
                Console.WriteLine("-----------------------");
                Console.WriteLine(
                    "Home ERP comes with the option of setting up a local application or connecting to a database for your data");
                Console.WriteLine(
                    "A Local Application stores all data within the Home ERP Files found at C:\\HomeErp\\data\\");
                Console.WriteLine("This data is only available to this computer and will not work elsewhere");
                Console.WriteLine(
                    "If you would like to be able to modify, change or access this information from anywhere, you will want to set up a database connection.");
            }
        } while (exitWhile == false);
    }

    public void ConfigLocal()
    {
        DirectoryInfo diBin = new DirectoryInfo(@"C:\HomeErp\bin");
        DirectoryInfo diData = new DirectoryInfo(@"C:\HomeErp\data");
        try
        {
            if (!diBin.Exists)
            {
                diBin.Create();
            }
            if (!diData.Exists)
            {
                diData.Create();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("HomeErp folder does not exist, creating...");
            DirectoryInfo diHome = new DirectoryInfo(@"C:\HomeErp");
            diHome.Create();
            if (!diBin.Exists)
            {
                diBin.Create();
            }
            if (!diData.Exists)
            {
                diData.Create();
            }
        }
       
        //install sqlite server
        if (Initialize())
        {
            Console.WriteLine("Database initialized successfully at C:/HomeERP/data/database.db");
        }
        ValidateConnection();
    }

    public bool Initialize()
    {
        try
        {
            // Ensure the directory structure exists
            if (!Directory.Exists(BASE_PATH))
            {
                Directory.CreateDirectory(BASE_PATH);
            }

            // Create the database and tables
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                // Example table creation - modify according to your needs
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Users (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Username TEXT NOT NULL UNIQUE,
                            CreatedAt TEXT NOT NULL DEFAULT (datetime('now'))
                        );

                        CREATE TABLE IF NOT EXISTS Settings (
                            Key TEXT PRIMARY KEY,
                            Value TEXT NOT NULL
                        );";
                    
                    command.ExecuteNonQuery();
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database initialization failed: {ex.Message}");
            return false;
        }
    }

    public bool ValidateConnection()
    {
        try
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT 1;";
                    command.ExecuteScalar();
                }
            }
            return true;
        }
        catch
        {
            return false;
        }
    }
}