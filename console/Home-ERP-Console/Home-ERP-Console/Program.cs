namespace Home_ERP_Console;
using Microsoft.Data.Sqlite;

class Program
{
    static void Main(string[] args)
    {
        Loading loading = new Loading();
        loading.StartLoading();
    }

}