namespace Home_ERP_Console;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Collections.Generic;
using System.Text;
/*
TODO:
    Finish user set up process
    generate config file
    start building actual program
 */
public class ConfigurationSetUp
{
    private const string BasePath = @"C:\HomeERP\data";
    private readonly string _connectionString;

    public ConfigurationSetUp()
    {
        var dbPath = Path.Combine(BasePath, "database.db");
        _connectionString = $"Data Source={dbPath}";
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
                Console.WriteLine("Creating bin directory");
            }
            if (!diData.Exists)
            {
                diData.Create();
                Console.WriteLine("Creating data directory");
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
                Console.WriteLine("Creating bin directory");
            }
            if (!diData.Exists)
            {
                diData.Create();
                Console.WriteLine("Creating data directory");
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
            if (!Directory.Exists(BasePath))
            {
                Directory.CreateDirectory(BasePath);
            }

            // Create the database and tables
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                // Example table creation - modify according to your needs
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
CREATE TABLE Role (
    RoleID INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(100) NOT NULL UNIQUE,
    Description TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);
CREATE TABLE Permission (
    PermissionID INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(100) NOT NULL UNIQUE,
    Description TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);
CREATE TABLE User (
    UserID INT PRIMARY KEY AUTO_INCREMENT,
    Username VARCHAR(100) NOT NULL UNIQUE,
    HashedPassword VARCHAR(255) NOT NULL,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Phone VARCHAR(20),
    Status ENUM('Active', 'Locked', 'Deactivated') DEFAULT 'Active',
    RoleID INT,
    EmailVerified BOOLEAN DEFAULT FALSE,
    PhoneVerified BOOLEAN DEFAULT FALSE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (RoleID) REFERENCES Role(RoleID),
);

CREATE TABLE RolePermission (
    RoleID INT,
    PermissionID INT,
    PRIMARY KEY (RoleID, PermissionID),
    FOREIGN KEY (RoleID) REFERENCES Role(RoleID) ON DELETE CASCADE,
    FOREIGN KEY (PermissionID) REFERENCES Permission(PermissionID) ON DELETE CASCADE
);
CREATE TABLE AuditLog (
    LogID INT PRIMARY KEY AUTO_INCREMENT,
    UserID INT NOT NULL,
    Activity VARCHAR(255) NOT NULL,
    Timestamp DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserID) REFERENCES User(UserID) ON DELETE CASCADE
);

CREATE TABLE UserPermission (
    UserID INT,
    PermissionID INT,
    PRIMARY KEY (UserID, PermissionID),
    FOREIGN KEY (UserID) REFERENCES User(UserID) ON DELETE CASCADE,
    FOREIGN KEY (PermissionID) REFERENCES Permission(PermissionID) ON DELETE CASCADE
);

CREATE TABLE Session (
    SessionID INT PRIMARY KEY AUTO_INCREMENT,
    UserID INT NOT NULL,
    Token VARCHAR(255) NOT NULL UNIQUE,
    IPAddress VARCHAR(45),
    ExpiresAt DATETIME NOT NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserID) REFERENCES User(UserID) ON DELETE CASCADE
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

    internal void createRootUser()
    {
        string rootUserName;
        string rootPassword = null;
        Console.WriteLine("Set Root Username");
        rootUserName = Console.ReadLine();
        Console.WriteLine("Set Root Password");
        while (true)
        {
            var key = System.Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
                break;
            rootPassword += key.KeyChar;
        }
        try
        {
            // Ensure the directory structure exists
            if (!Directory.Exists(BasePath))
            {
                Directory.CreateDirectory(BasePath);
            }

            // Create the database and tables
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                // Example table creation - modify according to your needs
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"";
                    command.ExecuteNonQuery();
                }
            }
        }catch (Exception ex)
        {
            Console.WriteLine($"Database initialization failed: {ex.Message}");
        }
    }
}