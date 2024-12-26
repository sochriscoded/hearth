namespace Home_ERP_Console;

public class ConfigurationSetUp
{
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
        //make bin folders (if they don't exist)
        //make data folder if it doesn't exist
        //install sqlite server
        // 1. set up user id and pass
        //2.  generate .env file for user id, pass and connection string
        //3. Install sqlite to /data folder
        //4. generate tables
    }   
}